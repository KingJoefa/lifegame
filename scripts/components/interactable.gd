extends Area2D
class_name Interactable
## Base class for interactable objects in the game.
## Configured from moment JSON data.

signal examined(memory_id: String, memory_text: String)

## Memory data (set from JSON or export)
@export var memory_id: String = ""
@export_multiline var memory_text: String = ""
@export var one_time_only: bool = false

## Stat changes when examined (from JSON)
var stat_deltas: Dictionary = {}

## Visual feedback
@export var highlight_color: Color = Color(1.0, 1.0, 0.8, 1.0)
@export var normal_color: Color = Color(1.0, 1.0, 1.0, 1.0)

## State
var is_highlighted: bool = false
var has_been_examined: bool = false

## References
@onready var visual: ColorRect = get_node_or_null("Visual")
@onready var prompt_label: Label = get_node_or_null("PromptLabel")
@onready var highlight_tween: Tween = null


func _ready() -> void:
	add_to_group("interactable")
	
	# Hide prompt initially
	if prompt_label:
		prompt_label.visible = false
		prompt_label.modulate.a = 0.0
	
	# Generate memory_id if not set
	if memory_id == "":
		memory_id = str(get_path()).sha256_text().substr(0, 8)


## Called when player interacts with this object
func interact(_player: Node2D) -> void:
	if one_time_only and has_been_examined:
		return
	
	has_been_examined = true
	
	# Register memory with GameManager
	if memory_text != "":
		GameManager.collect_memory(memory_id, memory_text)
	
	# Apply stat deltas
	_apply_stat_deltas()
	
	examined.emit(memory_id, memory_text)
	
	# Visual feedback
	_play_examine_effect()
	
	# Show dialogue if there's text
	if memory_text != "":
		_show_memory_text()


## Apply stat changes from this interactable
func _apply_stat_deltas() -> void:
	if stat_deltas.is_empty():
		return
	
	for stat_name in stat_deltas:
		var delta: int = stat_deltas[stat_name]
		GameManager.modify_stat(stat_name, delta)


## Highlight this object (called when player is nearby)
func highlight() -> void:
	if is_highlighted:
		return
	
	is_highlighted = true
	
	# Animate highlight
	if highlight_tween:
		highlight_tween.kill()
	
	highlight_tween = create_tween()
	highlight_tween.set_ease(Tween.EASE_OUT)
	highlight_tween.set_trans(Tween.TRANS_CUBIC)
	
	if visual:
		highlight_tween.tween_property(visual, "modulate", highlight_color, 0.3)
	
	# Show prompt
	if prompt_label:
		prompt_label.visible = true
		highlight_tween.parallel().tween_property(prompt_label, "modulate:a", 1.0, 0.3)


## Remove highlight from this object
func unhighlight() -> void:
	if not is_highlighted:
		return
	
	is_highlighted = false
	
	# Animate unhighlight
	if highlight_tween:
		highlight_tween.kill()
	
	highlight_tween = create_tween()
	highlight_tween.set_ease(Tween.EASE_OUT)
	highlight_tween.set_trans(Tween.TRANS_CUBIC)
	
	if visual:
		highlight_tween.tween_property(visual, "modulate", normal_color, 0.3)
	
	# Hide prompt
	if prompt_label:
		highlight_tween.parallel().tween_property(prompt_label, "modulate:a", 0.0, 0.3)
		highlight_tween.tween_callback(func(): prompt_label.visible = false)


## Play visual effect when examined
func _play_examine_effect() -> void:
	if not visual:
		return
	
	var effect_tween: Tween = create_tween()
	effect_tween.set_ease(Tween.EASE_OUT)
	effect_tween.set_trans(Tween.TRANS_ELASTIC)
	
	# Brief brightness pulse
	effect_tween.tween_property(visual, "modulate", Color(1.3, 1.3, 1.1, 1.0), 0.15)
	effect_tween.tween_property(visual, "modulate", highlight_color if is_highlighted else normal_color, 0.3)


## Show the memory text (can be overridden for custom display)
func _show_memory_text() -> void:
	# Find dialogue overlay in scene tree
	var dialogue: Node = get_tree().get_first_node_in_group("dialogue_overlay")
	if dialogue and dialogue.has_method("show_text"):
		dialogue.show_text(memory_text)
	else:
		# Fallback: just print
		print("[Memory] %s" % memory_text)
