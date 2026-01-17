extends Control
## End of Stage screen UI controller

@onready var title_label: Label = $Panel/VBoxContainer/TitleLabel
@onready var area_label: Label = $Panel/VBoxContainer/AreaLabel
@onready var memories_discovered_label: Label = $Panel/VBoxContainer/StatsContainer/MemoriesDiscovered
@onready var memories_kept_label: Label = $Panel/VBoxContainer/StatsContainer/MemoriesKept
@onready var time_spent_label: Label = $Panel/VBoxContainer/StatsContainer/TimeSpent
@onready var continue_button: Button = $Panel/VBoxContainer/ContinueButton
@onready var panel: PanelContainer = $Panel


func _ready() -> void:
	_populate_stats()
	_setup_buttons()
	_animate_intro()


func _populate_stats() -> void:
	var area: String = GameManager.current_area
	var area_display: String = GameManager.get_area_display_name(area)
	var total_memories: int = GameManager.get_total_area_memories(area)
	var collected: int = GameManager.get_area_memories(area).size()
	var kept: int = GameManager.stats.memories_kept.size()
	var time: float = GameManager.stats.total_time
	
	if title_label:
		title_label.text = "CHAPTER COMPLETE"
	
	if area_label:
		area_label.text = '"%s"' % area_display
	
	if memories_discovered_label:
		memories_discovered_label.text = "Memories Discovered: %d / %d" % [collected, total_memories]
	
	if memories_kept_label:
		memories_kept_label.text = "Memories Kept: %d" % kept
	
	if time_spent_label:
		time_spent_label.text = "Time Spent: %s" % GameManager.format_time(time)


func _setup_buttons() -> void:
	if continue_button:
		continue_button.pressed.connect(_on_continue_pressed)


func _animate_intro() -> void:
	if not panel:
		return
	
	# Start invisible and scaled down
	panel.modulate.a = 0.0
	panel.scale = Vector2(0.9, 0.9)
	panel.pivot_offset = panel.size / 2
	
	var tween: Tween = create_tween()
	tween.set_ease(Tween.EASE_OUT)
	tween.set_trans(Tween.TRANS_BACK)
	tween.set_parallel(true)
	tween.tween_property(panel, "modulate:a", 1.0, 0.5)
	tween.tween_property(panel, "scale", Vector2(1.0, 1.0), 0.5)


func _on_continue_pressed() -> void:
	var tween: Tween = create_tween()
	tween.set_ease(Tween.EASE_IN)
	tween.set_trans(Tween.TRANS_CUBIC)
	tween.tween_property(self, "modulate:a", 0.0, 0.5)
	tween.tween_callback(GameManager.return_to_menu)
