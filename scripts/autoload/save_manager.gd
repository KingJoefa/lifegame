extends Node
## SaveManager Autoload
## Handles save/load functionality with web compatibility.

const SAVE_PATH: String = "user://life_journey_save.json"

signal game_saved
signal game_loaded

var _is_web: bool = false


func _ready() -> void:
	print("[SaveManager] _ready() called")
	_is_web = OS.has_feature("web")
	call_deferred("_delayed_init")


func _delayed_init() -> void:
	print("[SaveManager] === INIT START ===")
	print("[SaveManager] Platform: web=%s" % _is_web)
	
	# Check if save file exists
	var save_exists := FileAccess.file_exists(SAVE_PATH)
	print("[SaveManager] Save file exists: %s" % save_exists)
	
	# List directory contents
	var dir := DirAccess.open("user://")
	if dir:
		var files := dir.get_files()
		print("[SaveManager] user:// has %d files: %s" % [files.size(), files])
	else:
		print("[SaveManager] Could not open user://")
	
	print("[SaveManager] === INIT END ===")


## Check if a save file exists
func has_save() -> bool:
	var exists: bool = FileAccess.file_exists(SAVE_PATH)
	print("[SaveManager] Checking for save at %s: %s" % [SAVE_PATH, exists])
	return exists


## Save current game state
func save_game() -> void:
	var save_data: Dictionary = {
		"version": 1,
		"timestamp": Time.get_datetime_string_from_system(),
		"current_area": GameManager.current_area,
		"current_moment": GameManager.current_moment,
		"overcome_completed": GameManager.overcome_complete,
		"stats": GameManager.stats.duplicate(true)
	}
	
	var json_string: String = JSON.stringify(save_data, "\t")
	
	var file: FileAccess = FileAccess.open(SAVE_PATH, FileAccess.WRITE)
	if file:
		file.store_string(json_string)
		file.close()
		
		# Sync to IndexedDB on web builds
		if _is_web:
			_sync_filesystem()
		
		game_saved.emit()
		print("[SaveManager] Game saved successfully")
	else:
		push_error("[SaveManager] Failed to save game: " + str(FileAccess.get_open_error()))


## Load game state
func load_game() -> bool:
	if not has_save():
		push_warning("[SaveManager] No save file found")
		return false
	
	var file: FileAccess = FileAccess.open(SAVE_PATH, FileAccess.READ)
	if not file:
		push_error("[SaveManager] Failed to open save file")
		return false
	
	var json_string: String = file.get_as_text()
	file.close()
	
	var json: JSON = JSON.new()
	var parse_result: Error = json.parse(json_string)
	
	if parse_result != OK:
		push_error("[SaveManager] Failed to parse save file: " + json.get_error_message())
		return false
	
	var save_data: Dictionary = json.get_data()
	
	# Validate version
	if not save_data.has("version"):
		push_warning("[SaveManager] Save file missing version, may be incompatible")
	
	# Restore state
	GameManager.current_area = save_data.get("current_area", "home")
	GameManager.current_moment = save_data.get("current_moment", 0)
	GameManager.overcome_complete = save_data.get("overcome_completed", false)
	
	# Restore stats
	if save_data.has("stats"):
		var loaded_stats: Dictionary = save_data.stats
		GameManager.stats.memories_collected = loaded_stats.get("memories_collected", 0)
		GameManager.stats.memories_kept = loaded_stats.get("memories_kept", [])
		GameManager.stats.collected_memories = loaded_stats.get("collected_memories", [])
		GameManager.stats.total_time = loaded_stats.get("total_time", 0.0)
		GameManager.stats.moment_times = loaded_stats.get("moment_times", {})
		GameManager.stats.areas_completed = loaded_stats.get("areas_completed", [])
	
	game_loaded.emit()
	print("[SaveManager] Game loaded successfully")
	return true


## Delete save file
func delete_save() -> void:
	if has_save():
		DirAccess.remove_absolute(SAVE_PATH)
		print("[SaveManager] Save file deleted")


## Get save info without loading
func get_save_info() -> Dictionary:
	if not has_save():
		return {}
	
	var file: FileAccess = FileAccess.open(SAVE_PATH, FileAccess.READ)
	if not file:
		return {}
	
	var json_string: String = file.get_as_text()
	file.close()
	
	var json: JSON = JSON.new()
	if json.parse(json_string) != OK:
		return {}
	
	var save_data: Dictionary = json.get_data()
	
	return {
		"timestamp": save_data.get("timestamp", "Unknown"),
		"area": save_data.get("current_area", "home"),
		"moment": save_data.get("current_moment", 0),
		"memories": save_data.get("stats", {}).get("memories_collected", 0)
	}


## Sync filesystem to IndexedDB (web only)
## Note: On web, file writes are async. This helps ensure persistence.
func _sync_filesystem() -> void:
	if not _is_web:
		return
	
	# On web builds, closing the file should trigger IndexedDB write
	# The actual sync happens through Godot's internal Emscripten FS sync
	print("[SaveManager] Web filesystem sync (implicit via file close)")


## Debug: List contents of user:// directory
func _list_user_directory() -> void:
	var dir := DirAccess.open("user://")
	if dir:
		print("[SaveManager] user:// contents:")
		dir.list_dir_begin()
		var file_name := dir.get_next()
		while file_name != "":
			print("  - %s" % file_name)
			file_name = dir.get_next()
		dir.list_dir_end()
		if dir.get_files().is_empty():
			print("  (empty)")
	else:
		print("[SaveManager] Could not open user:// directory")
