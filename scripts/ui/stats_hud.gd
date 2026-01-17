extends CanvasLayer
class_name StatsHUD
## Minimal Stats HUD - toggleable, off by default.
## Per ART_DIRECTION.md: "invisible when possible"

## Toggle visibility with Tab key (or assigned action)
@export var toggle_action: String = "toggle_stats"
@export var start_visible: bool = false

@onready var panel: PanelContainer = $Panel
@onready var stats_container: VBoxContainer = $Panel/MarginContainer/VBoxContainer

var stat_labels: Dictionary = {}


func _ready() -> void:
	layer = 50
	visible = start_visible
	
	if panel:
		panel.modulate.a = 0.0 if not start_visible else 0.85
	
	_create_stat_labels()
	_connect_signals()


func _create_stat_labels() -> void:
	if not stats_container:
		return
	
	# Clear existing
	for child in stats_container.get_children():
		child.queue_free()
	
	# Create label for each tracked stat
	var display_stats := ["health", "focus", "curiosity", "relationships"]
	
	for stat_name in display_stats:
		var label := Label.new()
		label.name = stat_name.capitalize() + "Label"
		label.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT
		stats_container.add_child(label)
		stat_labels[stat_name] = label
	
	_update_all_stats()


func _connect_signals() -> void:
	GameManager.stat_changed.connect(_on_stat_changed)
	GameManager.memory_collected.connect(_on_memory_collected)


func _update_all_stats() -> void:
	for stat_name in stat_labels:
		var value: int = GameManager.get_stat(stat_name)
		stat_labels[stat_name].text = "%s: %d" % [stat_name.capitalize(), value]


func _on_stat_changed(stat_name: String, _old: int, new_value: int) -> void:
	if stat_labels.has(stat_name):
		stat_labels[stat_name].text = "%s: %d" % [stat_name.capitalize(), new_value]
		_flash_label(stat_labels[stat_name])


func _on_memory_collected(_id: String, _text: String) -> void:
	# Could show a brief indicator, but keeping minimal
	pass


func _flash_label(label: Label) -> void:
	var tween := create_tween()
	tween.tween_property(label, "modulate", Color(1.2, 1.2, 0.8), 0.15)
	tween.tween_property(label, "modulate", Color.WHITE, 0.3)


func _unhandled_input(event: InputEvent) -> void:
	# Toggle with Tab key (fallback if action not defined)
	if event is InputEventKey and event.pressed and event.keycode == KEY_TAB:
		toggle()
		get_viewport().set_input_as_handled()


func toggle() -> void:
	visible = not visible
	
	if panel:
		var tween := create_tween()
		tween.set_ease(Tween.EASE_OUT)
		if visible:
			tween.tween_property(panel, "modulate:a", 0.85, 0.2)
		else:
			tween.tween_property(panel, "modulate:a", 0.0, 0.2)


func show_hud() -> void:
	visible = true
	if panel:
		var tween := create_tween()
		tween.tween_property(panel, "modulate:a", 0.85, 0.2)


func hide_hud() -> void:
	if panel:
		var tween := create_tween()
		tween.tween_property(panel, "modulate:a", 0.0, 0.2)
		tween.tween_callback(func(): visible = false)
