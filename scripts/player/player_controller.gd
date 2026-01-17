extends CharacterBody2D
class_name PlayerController
## Player controller for the Life Journey game.
## Handles horizontal movement and interaction with objects.
## Movement is constrained to left/right only (no vertical).

signal interacted_with(interactable: Node2D)

## Movement settings (contemplative pace per GAME_DESIGN.md)
## At 320×180 base resolution with scroll_width 480–640px:
## - 20 px/s = too slow (24–32 sec traversal)
## - 45 px/s = contemplative but not sluggish (10–14 sec traversal)
## - 60 px/s = brisk exploration pace
@export var move_speed: float = 45.0
@export var acceleration: float = 180.0
@export var friction: float = 270.0

## Backtracking within vignette (per GAME_DESIGN.md)
## Player CAN go left within current moment (local micro-backtracking)
## This does NOT imply "going back in time" - it's spatial, not temporal
## Progression gates at moment boundaries enforce left→right chronology
@export var allow_backtrack_in_vignette: bool = true

## Visual references
@onready var sprite: Sprite2D = $Sprite2D
@onready var animation_player: AnimationPlayer = $AnimationPlayer
@onready var interaction_area: Area2D = $InteractionArea

## State
var facing_right: bool = true
var can_move: bool = true
var nearby_interactables: Array[Node2D] = []
var current_interactable: Node2D = null

## Scene bounds (set by moment loader)
var left_bound: float = 0.0
var right_bound: float = 320.0


func _ready() -> void:
	add_to_group("player")
	
	# Connect interaction area signals
	interaction_area.body_entered.connect(_on_interactable_entered)
	interaction_area.body_exited.connect(_on_interactable_exited)
	interaction_area.area_entered.connect(_on_interactable_area_entered)
	interaction_area.area_exited.connect(_on_interactable_area_exited)


func _physics_process(delta: float) -> void:
	if not can_move:
		velocity.x = move_toward(velocity.x, 0, friction * delta)
		move_and_slide()
		return
	
	var input_dir: float = Input.get_axis("move_left", "move_right")
	
	# Block leftward movement if backtracking disabled
	if not allow_backtrack_in_vignette and input_dir < 0:
		input_dir = 0
	
	if input_dir != 0:
		# Accelerate toward target velocity
		velocity.x = move_toward(velocity.x, input_dir * move_speed, acceleration * delta)
		
		# Update facing direction
		if input_dir > 0 and not facing_right:
			facing_right = true
			sprite.flip_h = false
		elif input_dir < 0 and facing_right:
			facing_right = false
			sprite.flip_h = true
		
		_play_animation("walk")
	else:
		# Apply friction
		velocity.x = move_toward(velocity.x, 0, friction * delta)
		_play_animation("idle")
	
	move_and_slide()
	
	# Clamp to scene bounds
	global_position.x = clamp(global_position.x, left_bound, right_bound)
	
	_update_current_interactable()


func _unhandled_input(event: InputEvent) -> void:
	if event.is_action_pressed("interact") and current_interactable:
		_interact_with(current_interactable)


## Set movement bounds (called by moment loader)
func set_bounds(left: float, right: float) -> void:
	left_bound = left
	right_bound = right


## Interact with an object
func _interact_with(target: Node2D) -> void:
	if target.has_method("interact"):
		target.interact(self)
		interacted_with.emit(target)


## Update which interactable is highlighted
func _update_current_interactable() -> void:
	if nearby_interactables.is_empty():
		if current_interactable:
			_unhighlight(current_interactable)
			current_interactable = null
		return
	
	# Find closest interactable
	var closest: Node2D = null
	var closest_dist: float = INF
	
	for obj in nearby_interactables:
		if not is_instance_valid(obj):
			continue
		var dist: float = global_position.distance_to(obj.global_position)
		if dist < closest_dist:
			closest_dist = dist
			closest = obj
	
	if closest != current_interactable:
		if current_interactable:
			_unhighlight(current_interactable)
		current_interactable = closest
		if current_interactable:
			_highlight(current_interactable)


## Highlight an interactable object
func _highlight(obj: Node2D) -> void:
	if obj.has_method("highlight"):
		obj.highlight()


## Remove highlight from an interactable object
func _unhighlight(obj: Node2D) -> void:
	if obj.has_method("unhighlight"):
		obj.unhighlight()


## Play animation if available
func _play_animation(anim_name: String) -> void:
	if animation_player and animation_player.has_animation(anim_name):
		if animation_player.current_animation != anim_name:
			animation_player.play(anim_name)


## Handle body entering interaction area
func _on_interactable_entered(body: Node2D) -> void:
	if body.is_in_group("interactable"):
		nearby_interactables.append(body)


## Handle body exiting interaction area
func _on_interactable_exited(body: Node2D) -> void:
	nearby_interactables.erase(body)


## Handle area entering interaction area (for Area2D interactables)
func _on_interactable_area_entered(area: Area2D) -> void:
	if area.is_in_group("interactable"):
		nearby_interactables.append(area)


## Handle area exiting interaction area
func _on_interactable_area_exited(area: Area2D) -> void:
	nearby_interactables.erase(area)


## Disable player movement (for cutscenes, dialogue, etc.)
func disable_movement() -> void:
	can_move = false
	_play_animation("idle")


## Re-enable player movement
func enable_movement() -> void:
	can_move = true
