extends CanvasLayer
## Dialogue overlay for displaying memory text

@onready var panel: PanelContainer = $Panel
@onready var text_label: Label = $Panel/MarginContainer/TextLabel
@onready var continue_hint: Label = $Panel/ContinueHint

var is_showing: bool = false
var _auto_hide_timer: Timer = null


func _ready() -> void:
	add_to_group("dialogue_overlay")
	hide_immediately()
	
	# Create auto-hide timer
	_auto_hide_timer = Timer.new()
	_auto_hide_timer.one_shot = true
	_auto_hide_timer.timeout.connect(_on_auto_hide)
	add_child(_auto_hide_timer)


func _input(event: InputEvent) -> void:
	if is_showing and event.is_action_pressed("interact"):
		hide_text()
		get_viewport().set_input_as_handled()


## Show text with fade animation
func show_text(text: String, auto_hide_seconds: float = 0.0) -> void:
	if text_label:
		text_label.text = text
	
	is_showing = true
	panel.visible = true
	
	# Fade in
	var tween: Tween = create_tween()
	tween.set_ease(Tween.EASE_OUT)
	tween.set_trans(Tween.TRANS_CUBIC)
	tween.tween_property(panel, "modulate:a", 1.0, 0.5)
	
	# Optional auto-hide
	if auto_hide_seconds > 0:
		_auto_hide_timer.start(auto_hide_seconds)
	
	# Disable player movement while showing
	var player: PlayerController = get_tree().get_first_node_in_group("player") as PlayerController
	if player:
		player.disable_movement()


## Hide text with fade animation
func hide_text() -> void:
	if not is_showing:
		return
	
	is_showing = false
	_auto_hide_timer.stop()
	
	var tween: Tween = create_tween()
	tween.set_ease(Tween.EASE_IN)
	tween.set_trans(Tween.TRANS_CUBIC)
	tween.tween_property(panel, "modulate:a", 0.0, 0.3)
	tween.tween_callback(func(): panel.visible = false)
	
	# Re-enable player movement
	var player: PlayerController = get_tree().get_first_node_in_group("player") as PlayerController
	if player:
		player.enable_movement()


## Hide immediately without animation
func hide_immediately() -> void:
	is_showing = false
	panel.visible = false
	panel.modulate.a = 0.0


func _on_auto_hide() -> void:
	hide_text()
