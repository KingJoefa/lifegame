extends Node2D
class_name MomentBase
## Base class for data-driven moment scenes.
## Loads configuration from MomentData autoload.
## Enforces camera and movement constraints from ART_DIRECTION.md.

signal moment_ready
signal transition_requested

## Moment identification (set by loader or export)
@export var area_id: String = "home"
@export var moment_index: int = 0

## Runtime data (loaded from JSON)
var moment_data: Dictionary = {}
var interactables_data: Array = []

## Scene components (created at runtime)
var player: PlayerController
var camera: CinematicCamera
var dialogue_overlay: CanvasLayer

## Ground level (from data)
var ground_y: float = 140.0
var scene_width: float = 320.0
var scroll_width: float = 320.0


func _ready() -> void:
	_load_moment_data()
	_build_scene()
	moment_ready.emit()


func _load_moment_data() -> void:
	moment_data = MomentData.get_moment(area_id, moment_index)
	
	if moment_data.is_empty():
		push_error("[MomentBase] Failed to load moment data for %s:%d" % [area_id, moment_index])
		return
	
	interactables_data = moment_data.get("interactables", [])
	ground_y = moment_data.get("ground_y", 140.0)
	scene_width = moment_data.get("scene_width", 320.0)
	scroll_width = moment_data.get("scroll_width", 320.0)


func _build_scene() -> void:
	_create_background()
	_create_ground()
	_create_interactables()
	_create_player()
	_create_camera()
	_create_boundaries()
	_create_dialogue_overlay()
	_setup_ambient()


func _create_background() -> void:
	var palette: Dictionary = moment_data.get("palette", {})
	var dominant: String = palette.get("dominant", "#4B3D2F")
	
	var bg := ColorRect.new()
	bg.name = "Background"
	bg.color = Color.from_string(dominant, Color.DIM_GRAY)
	bg.size = Vector2(scroll_width, 180)
	bg.z_index = -10
	add_child(bg)


func _create_ground() -> void:
	var ground := StaticBody2D.new()
	ground.name = "Ground"
	ground.position = Vector2(scroll_width / 2, ground_y + 20)
	
	var collision := CollisionShape2D.new()
	var shape := RectangleShape2D.new()
	shape.size = Vector2(scroll_width, 40)
	collision.shape = shape
	ground.add_child(collision)
	
	var visual := ColorRect.new()
	visual.color = Color.from_string("#6B5B4F", Color.SADDLE_BROWN)
	visual.size = Vector2(scroll_width, 60)
	visual.position = Vector2(-scroll_width / 2, -20)
	ground.add_child(visual)
	
	add_child(ground)


func _create_interactables() -> void:
	var container := Node2D.new()
	container.name = "Interactables"
	add_child(container)
	
	for data in interactables_data:
		var interactable := _create_interactable_from_data(data)
		container.add_child(interactable)


func _create_interactable_from_data(data: Dictionary) -> Area2D:
	var obj := Area2D.new()
	obj.name = data.get("name", "Interactable")
	obj.position = Vector2(data.get("x", 100), data.get("y", 130))
	obj.collision_layer = 2
	obj.collision_mask = 0
	obj.add_to_group("interactable")
	
	# Attach interactable script with data
	var script := preload("res://scripts/components/interactable.gd")
	obj.set_script(script)
	obj.memory_id = data.get("id", "")
	obj.memory_text = data.get("text", "")
	obj.stat_deltas = data.get("stat_deltas", {})
	
	# Visual
	var visual := ColorRect.new()
	visual.name = "Visual"
	var width: float = data.get("width", 32)
	var height: float = data.get("height", 32)
	visual.size = Vector2(width, height)
	visual.position = Vector2(-width / 2, -height / 2)
	visual.color = Color.from_string(data.get("color", "#E8B34B"), Color.GOLD)
	obj.add_child(visual)
	
	# Collision
	var collision := CollisionShape2D.new()
	var shape := RectangleShape2D.new()
	shape.size = Vector2(width, height)
	collision.shape = shape
	obj.add_child(collision)
	
	# Prompt label
	var prompt := Label.new()
	prompt.name = "PromptLabel"
	prompt.text = "[E] " + data.get("type", "Examine").capitalize()
	prompt.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	prompt.position = Vector2(-30, -height / 2 - 12)
	prompt.visible = false
	obj.add_child(prompt)
	
	return obj


func _create_player() -> void:
	var player_scene := preload("res://scenes/player/player.tscn")
	player = player_scene.instantiate()
	player.name = "Player"
	
	var start_x: float = moment_data.get("player_start_x", 40)
	player.position = Vector2(start_x, ground_y)
	
	# Set bounds: can backtrack within vignette, but not past start
	player.set_bounds(0, scroll_width)
	player.allow_backtrack_in_vignette = true
	
	add_child(player)


func _create_camera() -> void:
	camera = CinematicCamera.new()
	camera.name = "Camera"
	camera.follow_target = player
	camera.scene_left = 0
	camera.scene_right = scroll_width
	camera.fixed_y = 90  # Center of 180px height
	
	add_child(camera)
	camera.make_current()  # Must be in tree first


func _create_boundaries() -> void:
	# Right boundary triggers transition
	var right := Area2D.new()
	right.name = "RightBoundary"
	right.position = Vector2(scroll_width - 5, 90)
	right.collision_layer = 4
	right.collision_mask = 1
	
	var collision := CollisionShape2D.new()
	var shape := RectangleShape2D.new()
	shape.size = Vector2(10, 180)
	collision.shape = shape
	right.add_child(collision)
	
	right.body_entered.connect(_on_right_boundary_entered)
	add_child(right)


func _create_dialogue_overlay() -> void:
	var overlay_scene := preload("res://scenes/ui/dialogue_overlay.tscn")
	dialogue_overlay = overlay_scene.instantiate()
	add_child(dialogue_overlay)


func _setup_ambient() -> void:
	var ambient: Dictionary = moment_data.get("ambient", {})
	var particle_type: String = ambient.get("particles", "")
	var particle_count: int = ambient.get("particle_count", 0)
	
	if particle_type.is_empty() or particle_count == 0:
		return
	
	var particles := CPUParticles2D.new()
	particles.name = "AmbientParticles"
	particles.position = Vector2(scroll_width / 2, 90)
	particles.amount = particle_count
	particles.lifetime = 8.0
	particles.speed_scale = 0.3
	particles.emission_shape = CPUParticles2D.EMISSION_SHAPE_RECTANGLE
	particles.emission_rect_extents = Vector2(scroll_width / 2, 90)
	
	match particle_type:
		"dust_motes":
			particles.direction = Vector2(0.5, -1)
			particles.spread = 45.0
			particles.gravity = Vector2(0, -5)
			particles.initial_velocity_min = 2.0
			particles.initial_velocity_max = 5.0
			particles.scale_amount_min = 1.0
			particles.scale_amount_max = 2.0
			particles.color = Color(1, 0.95, 0.8, 0.4)
		"steam":
			particles.direction = Vector2(0, -1)
			particles.spread = 20.0
			particles.gravity = Vector2(0, -10)
			particles.initial_velocity_min = 5.0
			particles.initial_velocity_max = 10.0
			particles.scale_amount_min = 2.0
			particles.scale_amount_max = 4.0
			particles.color = Color(0.9, 0.9, 0.9, 0.3)
		"leaves":
			particles.direction = Vector2(1, 1)
			particles.spread = 60.0
			particles.gravity = Vector2(5, 10)
			particles.initial_velocity_min = 3.0
			particles.initial_velocity_max = 8.0
			particles.scale_amount_min = 1.5
			particles.scale_amount_max = 3.0
			particles.color = Color(0.4, 0.5, 0.2, 0.5)
	
	add_child(particles)


func _on_right_boundary_entered(body: Node2D) -> void:
	if body is PlayerController:
		_transition_to_next()


func _transition_to_next() -> void:
	if player:
		player.disable_movement()
	
	# Slow pan right as visual transition
	if camera:
		camera.slow_pan_to(scroll_width - 100, 30.0)
	
	# Fade out
	var fade := ColorRect.new()
	fade.color = Color(0, 0, 0, 0)
	fade.size = Vector2(320, 180)
	
	var canvas := CanvasLayer.new()
	canvas.layer = 100
	canvas.add_child(fade)
	add_child(canvas)
	
	var tween := create_tween()
	tween.tween_property(fade, "color:a", 1.0, 0.5)
	tween.tween_callback(func(): 
		transition_requested.emit()
		GameManager.complete_moment()
	)
