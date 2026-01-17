extends Node2D
class_name OvercomeBase
## Overcome encounter - NOT a minigame.
## 
## This is a single reflective moment, not a separate game loop.
## The "abstract void with floating memories" is an OPTIONAL visual metaphor.
## Core mechanic: player selects which memories to keep. That's it.
##
## CONSTRAINTS:
## - No scoring
## - No fail state
## - No retry loop (confirm immediately progresses)
## - No timing pressure
## - All choices are valid

signal memory_selected(memory: Dictionary)
signal memory_deselected(memory: Dictionary)
signal selection_confirmed(kept_memories: Array)

## Configuration (from MomentData)
@export var area_name: String = "home"
var max_selections: int = 3

## State
var available_memories: Array = []
var selected_memories: Array = []
var is_confirmed: bool = false

## Node references
@onready var memory_container: Control = $UI/MemoryContainer
@onready var instruction_label: Label = $UI/InstructionLabel
@onready var counter_label: Label = $UI/CounterLabel
@onready var confirm_button: Button = $UI/ConfirmButton
@onready var animation_player: AnimationPlayer = get_node_or_null("AnimationPlayer")


func _ready() -> void:
	# Load from MomentData (data-driven)
	var overcome_data: Dictionary = MomentData.get_overcome(area_name)
	max_selections = overcome_data.get("max_keep", 3)
	
	# Get collected memories from GameManager
	available_memories = GameManager.get_area_memories(area_name)
	
	_setup_ui(overcome_data)
	_create_memory_cards()
	
	# Optional intro animation (visual only, doesn't block)
	if animation_player and animation_player.has_animation("intro"):
		animation_player.play("intro")


func _setup_ui(overcome_data: Dictionary) -> void:
	var instruction: String = overcome_data.get("instruction", "Choose memories to keep.")
	
	if instruction_label:
		instruction_label.text = instruction
	
	_update_counter()
	
	if confirm_button:
		confirm_button.pressed.connect(_on_confirm_pressed)
		# Can confirm with 0 selections (keeping nothing is valid)
		confirm_button.disabled = false


func _update_counter() -> void:
	if counter_label:
		counter_label.text = "%d / %d selected" % [selected_memories.size(), max_selections]


func _create_memory_cards() -> void:
	if not memory_container:
		return
	
	# Clear existing
	for child in memory_container.get_children():
		child.queue_free()
	
	# Create card for each collected memory
	for memory in available_memories:
		var card: Control = _create_memory_card(memory)
		memory_container.add_child(card)


func _create_memory_card(memory: Dictionary) -> Control:
	var card: PanelContainer = PanelContainer.new()
	card.custom_minimum_size = Vector2(80, 50)  # Sized for 320×180 base
	card.set_meta("memory_data", memory)
	card.set_meta("selected", false)
	
	var label: Label = Label.new()
	label.text = memory.get("text", "A memory...").substr(0, 30) + "..."
	label.autowrap_mode = TextServer.AUTOWRAP_WORD
	label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	card.add_child(label)
	
	card.gui_input.connect(_on_card_input.bind(card))
	
	return card


func _on_card_input(event: InputEvent, card: PanelContainer) -> void:
	if is_confirmed:
		return
	
	if event is InputEventMouseButton and event.pressed and event.button_index == MOUSE_BUTTON_LEFT:
		var memory: Dictionary = card.get_meta("memory_data")
		var is_selected: bool = card.get_meta("selected")
		
		if is_selected:
			_deselect_memory(card, memory)
		elif selected_memories.size() < max_selections:
			_select_memory(card, memory)


func _select_memory(card: PanelContainer, memory: Dictionary) -> void:
	card.set_meta("selected", true)
	selected_memories.append(memory)
	
	# Simple highlight (no elaborate animation)
	card.modulate = Color(1.0, 1.0, 0.7, 1.0)
	
	memory_selected.emit(memory)
	_update_counter()


func _deselect_memory(card: PanelContainer, memory: Dictionary) -> void:
	card.set_meta("selected", false)
	selected_memories.erase(memory)
	
	card.modulate = Color(1.0, 1.0, 1.0, 1.0)
	
	memory_deselected.emit(memory)
	_update_counter()


func _on_confirm_pressed() -> void:
	# Immediate confirmation - no retry loop, no second-guessing
	is_confirmed = true
	
	if confirm_button:
		confirm_button.disabled = true
	
	# Brief fade for non-selected (optional visual, not gameplay)
	_animate_fade_out()
	
	# Get memory IDs
	var kept_ids: Array = []
	for memory in selected_memories:
		kept_ids.append(memory.get("id", ""))
	
	selection_confirmed.emit(kept_ids)
	
	# Progress immediately - no minigame loop
	await get_tree().create_timer(1.0).timeout
	GameManager.complete_overcome(kept_ids)


func _animate_fade_out() -> void:
	if not memory_container:
		return
	
	var tween: Tween = create_tween()
	tween.set_parallel(true)
	
	for card in memory_container.get_children():
		var is_selected: bool = card.get_meta("selected", false)
		if not is_selected:
			tween.tween_property(card, "modulate:a", 0.0, 0.8)
