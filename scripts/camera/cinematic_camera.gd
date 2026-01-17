extends Camera2D
class_name CinematicCamera
## Cinematic side-scrolling camera with strict constraints.
## Enforces ART_DIRECTION.md "never" rules.

## === STRICT CONSTRAINTS (from ART_DIRECTION.md) ===
## NEVER: Free camera control
## NEVER: Vertical exploration  
## NEVER: Camera shake
## NEVER: Fast zooms
## NEVER: Breaking the horizontal plane

## Follow settings
@export var follow_target: Node2D
@export var follow_offset: Vector2 = Vector2(-30, 0)  # Player slightly left of center
@export var follow_smoothing: float = 3.0

## Scene bounds (horizontal only)
@export var scene_left: float = 0.0
@export var scene_right: float = 320.0
@export var fixed_y: float = 90.0  # Locked vertical position (half of 180)

## Slow pan/zoom (ONLY allowed camera movements)
var _pan_target: Vector2 = Vector2.ZERO
var _pan_active: bool = false
var _pan_speed: float = 20.0  # Slow pan speed

var _zoom_target: float = 1.0
var _zoom_active: bool = false
var _zoom_speed: float = 0.5  # Slow zoom speed
const ZOOM_MIN: float = 0.9  # Subtle zoom range only
const ZOOM_MAX: float = 1.1


func _ready() -> void:
	# Lock vertical position
	position.y = fixed_y
	
	# Disable any built-in smoothing that could cause vertical drift
	position_smoothing_enabled = false
	
	# Set initial zoom
	zoom = Vector2.ONE


func _process(delta: float) -> void:
	_update_follow(delta)
	_update_pan(delta)
	_update_zoom(delta)
	
	# ENFORCE: Vertical position is ALWAYS locked
	position.y = fixed_y


func _update_follow(delta: float) -> void:
	if not follow_target or _pan_active:
		return
	
	# Only follow horizontally
	var target_x: float = follow_target.global_position.x + follow_offset.x
	
	# Clamp to scene bounds
	var half_width: float = 160.0 / zoom.x  # Half viewport width
	target_x = clamp(target_x, scene_left + half_width, scene_right - half_width)
	
	# Smooth horizontal follow
	position.x = lerp(position.x, target_x, follow_smoothing * delta)


func _update_pan(delta: float) -> void:
	if not _pan_active:
		return
	
	# Slow pan toward target (horizontal only)
	position.x = move_toward(position.x, _pan_target.x, _pan_speed * delta)
	
	if abs(position.x - _pan_target.x) < 0.5:
		_pan_active = false


func _update_zoom(delta: float) -> void:
	if not _zoom_active:
		return
	
	# Slow zoom toward target
	var current: float = zoom.x
	var new_zoom: float = move_toward(current, _zoom_target, _zoom_speed * delta)
	zoom = Vector2(new_zoom, new_zoom)
	
	if abs(zoom.x - _zoom_target) < 0.01:
		_zoom_active = false
		zoom = Vector2(_zoom_target, _zoom_target)


## === PUBLIC API: Allowed camera movements ===

## Slow pan to a specific X position (for moment triggers)
func slow_pan_to(target_x: float, speed: float = 20.0) -> void:
	_pan_target = Vector2(target_x, fixed_y)
	_pan_speed = speed
	_pan_active = true


## Subtle zoom in for emotional beats (ONLY subtle allowed)
func subtle_zoom_in(target: float = 1.05, speed: float = 0.3) -> void:
	_zoom_target = clamp(target, ZOOM_MIN, ZOOM_MAX)
	_zoom_speed = speed
	_zoom_active = true


## Return to normal zoom
func reset_zoom(speed: float = 0.5) -> void:
	_zoom_target = 1.0
	_zoom_speed = speed
	_zoom_active = true


## Resume following target after a pan
func resume_follow() -> void:
	_pan_active = false


## Set scene bounds (called by moment loader)
func set_scene_bounds(left: float, right: float) -> void:
	scene_left = left
	scene_right = right


## === EXPLICITLY DISABLED (enforcing "never" rules) ===

## NO shake - this function intentionally does nothing
func shake(_intensity: float = 0.0, _duration: float = 0.0) -> void:
	push_warning("CinematicCamera: shake() called but is disabled per ART_DIRECTION.md")
	# Intentionally empty - camera shake is NEVER allowed


## NO vertical movement - this function intentionally does nothing  
func move_vertical(_offset: float) -> void:
	push_warning("CinematicCamera: vertical movement called but is disabled per ART_DIRECTION.md")
	# Intentionally empty - vertical exploration is NEVER allowed


## NO fast zoom - clamps to slow speed
func fast_zoom(_target: float) -> void:
	push_warning("CinematicCamera: fast_zoom() called but is disabled per ART_DIRECTION.md")
	# Convert to slow zoom instead
	subtle_zoom_in(_target, 0.3)
