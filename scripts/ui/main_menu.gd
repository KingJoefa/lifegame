extends Control
## Main Menu UI controller

@onready var new_game_button: Button = $VBoxContainer/NewGameButton
@onready var continue_button: Button = $VBoxContainer/ContinueButton
@onready var title_label: Label = $TitleLabel
@onready var subtitle_label: Label = $SubtitleLabel


func _ready() -> void:
	print("[MainMenu] _ready() called")
	_setup_buttons()
	_animate_intro()
	
	# On web, IndexedDB loads async — wait before checking saves
	print("[MainMenu] Setting up timer...")
	var wait_time := 1.0 if OS.has_feature("web") else 0.1
	get_tree().create_timer(wait_time).timeout.connect(_on_ready_timer_timeout)
	print("[MainMenu] Timer created, waiting %.1f seconds" % wait_time)


func _on_ready_timer_timeout() -> void:
	print("[MainMenu] === CHECKING SAVES ===")
	var has := SaveManager.has_save()
	print("[MainMenu] has_save() returned: %s" % has)
	_check_save_state()


func _setup_buttons() -> void:
	new_game_button.pressed.connect(_on_new_game_pressed)
	continue_button.pressed.connect(_on_continue_pressed)
	continue_button.visible = false  # Hidden until save check


func _check_save_state() -> void:
	var has_save: bool = SaveManager.has_save()
	
	if has_save:
		var save_info: Dictionary = SaveManager.get_save_info()
		var area: String = save_info.get("area", "home").capitalize()
		var moment: int = save_info.get("moment", 0) + 1
		continue_button.text = "Continue (%s - Moment %d)" % [area, moment]
		continue_button.visible = true
		print("[MainMenu] Save found: %s Moment %d" % [area, moment])
	else:
		continue_button.visible = false
		print("[MainMenu] No save found")


func _animate_intro() -> void:
	# Fade in elements
	modulate.a = 0.0
	
	var tween: Tween = create_tween()
	tween.set_ease(Tween.EASE_OUT)
	tween.set_trans(Tween.TRANS_CUBIC)
	tween.tween_property(self, "modulate:a", 1.0, 1.0)


func _on_new_game_pressed() -> void:
	_transition_out(GameManager.start_new_game)


func _on_continue_pressed() -> void:
	_transition_out(GameManager.continue_game)


func _transition_out(callback: Callable) -> void:
	var tween: Tween = create_tween()
	tween.set_ease(Tween.EASE_IN)
	tween.set_trans(Tween.TRANS_CUBIC)
	tween.tween_property(self, "modulate:a", 0.0, 0.5)
	tween.tween_callback(callback)
