extends Node
## GameManager Autoload
## Handles global game state, scene transitions, and stats tracking.
## Uses MomentData for fully data-driven moment and overcome loading.
## Zero code edits required to add new areas.

signal moment_started(area_name: String, moment_index: int)
signal moment_completed(area_name: String, moment_index: int)
signal memory_collected(memory_id: String, memory_text: String)
signal stat_changed(stat_name: String, old_value: int, new_value: int)
signal overcome_started(area_name: String)
signal overcome_completed(area_name: String, kept_memories: Array)
signal area_completed(area_name: String)

## Game state
enum GameState { MENU, PLAYING, OVERCOME, PAUSED, END_SCREEN }
var current_state: GameState = GameState.MENU

## Current progress
var current_area: String = "home"
var current_moment: int = 0
var overcome_complete: bool = false

## Long-term stats (per GAME_DESIGN.md)
var stats: Dictionary = {
	# RPG-lite stats (0-100)
	"health": 100,
	"money": 0,
	"focus": 50,
	"curiosity": 50,
	"relationships": 50,
	"reputation": 50,
	
	# Tracking stats
	"memories_collected": 0,
	"memories_kept": [],
	"collected_memories": [],
	"total_time": 0.0,
	"moment_times": {},
	"areas_completed": []
}

## UI scene paths (only non-data-driven scenes)
const UI_SCENES: Dictionary = {
	"main_menu": "res://scenes/ui/main_menu.tscn",
	"end_of_stage": "res://scenes/ui/end_of_stage.tscn"
}

## Default overcome scene (fallback if not in data)
const DEFAULT_OVERCOME_SCENE: String = "res://scenes/areas/home/overcome_letting_go.tscn"

var _moment_start_time: float = 0.0


func _ready() -> void:
	process_mode = Node.PROCESS_MODE_ALWAYS


func _process(delta: float) -> void:
	if current_state == GameState.PLAYING or current_state == GameState.OVERCOME:
		stats.total_time += delta


## Start a new game
func start_new_game() -> void:
	reset_stats()
	current_area = "home"
	current_moment = 0
	overcome_complete = false
	current_state = GameState.PLAYING
	_load_moment(current_area, current_moment)


## Continue from save
func continue_game() -> void:
	if SaveManager.has_save():
		SaveManager.load_game()
		current_state = GameState.PLAYING
		_load_moment(current_area, current_moment)
	else:
		start_new_game()


## Load a specific moment (fully data-driven)
func _load_moment(area: String, moment_index: int) -> void:
	var moment_count: int = MomentData.get_moment_count(area)
	
	if moment_count == 0:
		push_error("[GameManager] No moments found for area: %s" % area)
		return
	
	if moment_index >= moment_count:
		# All moments complete, go to overcome
		_load_overcome(area)
		return
	
	_moment_start_time = Time.get_ticks_msec() / 1000.0
	
	# Load the runtime moment scene and configure it
	var moment_scene: PackedScene = load("res://scenes/areas/moment_runtime.tscn")
	if not moment_scene:
		# Fallback: use MomentBase directly
		_load_moment_direct(area, moment_index)
		return
	
	var moment_instance: Node = moment_scene.instantiate()
	moment_instance.area_id = area
	moment_instance.moment_index = moment_index
	
	get_tree().root.add_child(moment_instance)
	if get_tree().current_scene:
		get_tree().current_scene.queue_free()
	get_tree().current_scene = moment_instance
	
	await get_tree().process_frame
	
	moment_started.emit(area, moment_index)
	SaveManager.save_game()


## Direct moment loading (fallback)
func _load_moment_direct(area: String, moment_index: int) -> void:
	var moment := MomentBase.new()
	moment.area_id = area
	moment.moment_index = moment_index
	
	get_tree().root.add_child(moment)
	if get_tree().current_scene:
		get_tree().current_scene.queue_free()
	get_tree().current_scene = moment
	
	await get_tree().process_frame
	
	moment_started.emit(area, moment_index)
	SaveManager.save_game()


## Complete current moment and advance
func complete_moment() -> void:
	var time_spent: float = (Time.get_ticks_msec() / 1000.0) - _moment_start_time
	var moment_key: String = "%s_%d" % [current_area, current_moment]
	stats.moment_times[moment_key] = time_spent
	
	moment_completed.emit(current_area, current_moment)
	
	current_moment += 1
	var moment_count: int = MomentData.get_moment_count(current_area)
	
	if current_moment >= moment_count:
		_load_overcome(current_area)
	else:
		_load_moment(current_area, current_moment)


## Load overcome battle (data-driven scene path)
func _load_overcome(area: String) -> void:
	current_state = GameState.OVERCOME
	
	# Get scene path from data (zero code edits to add areas)
	var area_data: Dictionary = MomentData.get_area(area)
	var scene_path: String = area_data.get("overcome_scene", DEFAULT_OVERCOME_SCENE)
	
	if not FileAccess.file_exists(scene_path):
		push_warning("[GameManager] Overcome scene not found: %s, using default" % scene_path)
		scene_path = DEFAULT_OVERCOME_SCENE
	
	get_tree().change_scene_to_file(scene_path)
	await get_tree().process_frame
	overcome_started.emit(area)


## Complete overcome and show end screen
func complete_overcome(kept_memory_ids: Array) -> void:
	stats.memories_kept = kept_memory_ids
	overcome_complete = true
	overcome_completed.emit(current_area, kept_memory_ids)
	
	if not current_area in stats.areas_completed:
		stats.areas_completed.append(current_area)
	
	SaveManager.save_game()
	show_end_screen()


## Show end of stage screen
func show_end_screen() -> void:
	current_state = GameState.END_SCREEN
	get_tree().change_scene_to_file(UI_SCENES.end_of_stage)


## Return to main menu
func return_to_menu() -> void:
	current_state = GameState.MENU
	get_tree().change_scene_to_file(UI_SCENES.main_menu)


## Modify a stat by delta (called by interactables)
func modify_stat(stat_name: String, delta: int) -> void:
	if not stats.has(stat_name):
		push_warning("[GameManager] Unknown stat: %s" % stat_name)
		return
	
	var old_value: int = stats[stat_name]
	var new_value: int = clamp(old_value + delta, 0, 100)
	stats[stat_name] = new_value
	
	stat_changed.emit(stat_name, old_value, new_value)


## Get a stat value
func get_stat(stat_name: String) -> int:
	return stats.get(stat_name, 0)


## Collect a memory
func collect_memory(memory_id: String, memory_text: String, area: String = "", moment: int = -1) -> void:
	var use_area: String = area if area != "" else current_area
	var use_moment: int = moment if moment >= 0 else current_moment
	
	for mem in stats.collected_memories:
		if mem.id == memory_id:
			return
	
	stats.collected_memories.append({
		"id": memory_id,
		"text": memory_text,
		"area": use_area,
		"moment": use_moment
	})
	stats.memories_collected += 1
	
	memory_collected.emit(memory_id, memory_text)


## Get memories for current area
func get_area_memories(area: String = "") -> Array:
	var use_area: String = area if area != "" else current_area
	var result: Array = []
	for mem in stats.collected_memories:
		if mem.area == use_area:
			result.append(mem)
	return result


## Get area display name (from MomentData)
func get_area_display_name(area: String = "") -> String:
	var use_area: String = area if area != "" else current_area
	var area_data: Dictionary = MomentData.get_area(use_area)
	if area_data.has("display_name"):
		return area_data.display_name
	return use_area.capitalize()


## Get max memories to keep (from MomentData)
func get_max_kept_memories(area: String = "") -> int:
	var use_area: String = area if area != "" else current_area
	var area_data: Dictionary = MomentData.get_area(use_area)
	if area_data.has("max_kept"):
		return area_data.max_kept
	return 3


## Get total memories in area (from MomentData)
func get_total_area_memories(area: String = "") -> int:
	var use_area: String = area if area != "" else current_area
	var area_data: Dictionary = MomentData.get_area(use_area)
	if area_data.has("total_memories"):
		return area_data.total_memories
	return 0


## Format time as M:SS
func format_time(seconds: float) -> String:
	var mins: int = int(seconds) / 60
	var secs: int = int(seconds) % 60
	return "%d:%02d" % [mins, secs]


## Reset stats for new game
func reset_stats() -> void:
	stats = {
		"health": 100,
		"money": 0,
		"focus": 50,
		"curiosity": 50,
		"relationships": 50,
		"reputation": 50,
		"memories_collected": 0,
		"memories_kept": [],
		"collected_memories": [],
		"total_time": 0.0,
		"moment_times": {},
		"areas_completed": []
	}


## Pause game
func pause_game() -> void:
	if current_state == GameState.PLAYING or current_state == GameState.OVERCOME:
		current_state = GameState.PAUSED
		get_tree().paused = true


## Resume game
func resume_game() -> void:
	if current_state == GameState.PAUSED:
		current_state = GameState.PLAYING
		get_tree().paused = false
