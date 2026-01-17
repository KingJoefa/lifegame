extends Node
## MomentValidator Autoload
## Validates moment data on boot and prints schema errors.
## Catches: missing IDs, duplicate IDs, invalid stat keys, bad scene paths.

const VALID_STATS: Array[String] = [
	"health", "money", "focus", "curiosity", "relationships", "reputation"
]

const VALID_EMOTIONAL_FUNCTIONS: Array[String] = [
	"setup", "rupture", "resolution"
]

const VALID_INTERACTABLE_TYPES: Array[String] = [
	"examine", "approach"
]

var errors: Array[String] = []
var warnings: Array[String] = []
var all_interactable_ids: Array[String] = []


func _ready() -> void:
	# Run validation after MomentData has loaded
	call_deferred("_validate_all_areas")


func _validate_all_areas() -> void:
	errors.clear()
	warnings.clear()
	all_interactable_ids.clear()
	
	var areas: Dictionary = MomentData.areas
	
	if areas.is_empty():
		_warn("No moment data loaded")
		_print_results()
		return
	
	for area_id in areas:
		_validate_area(area_id, areas[area_id])
	
	_print_results()


func _validate_area(area_id: String, data: Dictionary) -> void:
	var prefix := "[%s]" % area_id
	
	# Required fields
	if not data.has("id"):
		_error("%s Missing required field: id" % prefix)
	elif data.id != area_id:
		_warn("%s Area id '%s' doesn't match file key '%s'" % [prefix, data.id, area_id])
	
	if not data.has("display_name"):
		_error("%s Missing required field: display_name" % prefix)
	
	if not data.has("moments"):
		_error("%s Missing required field: moments" % prefix)
		return
	
	if not data.moments is Array:
		_error("%s 'moments' must be an array" % prefix)
		return
	
	# Validate overcome_scene path
	if data.has("overcome_scene"):
		var scene_path: String = data.overcome_scene
		if not scene_path.begins_with("res://"):
			_error("%s overcome_scene must start with 'res://': %s" % [prefix, scene_path])
		elif not _scene_exists(scene_path):
			_warn("%s overcome_scene file not found: %s" % [prefix, scene_path])
	else:
		_warn("%s Missing overcome_scene (will use default)" % prefix)
	
	# Validate max_kept
	if data.has("max_kept"):
		var max_kept: int = data.max_kept
		if max_kept < 1 or max_kept > 5:
			_error("%s max_kept must be 1-5, got: %d" % [prefix, max_kept])
	
	# Validate moments
	var moment_ids: Array[String] = []
	for i in data.moments.size():
		_validate_moment(area_id, i, data.moments[i], moment_ids)


func _validate_moment(area_id: String, index: int, data: Dictionary, moment_ids: Array[String]) -> void:
	var prefix := "[%s.moment[%d]]" % [area_id, index]
	
	# Required fields
	if not data.has("id"):
		_error("%s Missing required field: id" % prefix)
	else:
		if data.id in moment_ids:
			_error("%s Duplicate moment id: %s" % [prefix, data.id])
		else:
			moment_ids.append(data.id)
		prefix = "[%s.%s]" % [area_id, data.id]
	
	if not data.has("name"):
		_error("%s Missing required field: name" % prefix)
	
	# Validate emotional_function
	if data.has("emotional_function"):
		if not data.emotional_function in VALID_EMOTIONAL_FUNCTIONS:
			_error("%s Invalid emotional_function '%s'. Must be: %s" % [
				prefix, data.emotional_function, ", ".join(VALID_EMOTIONAL_FUNCTIONS)
			])
	else:
		_warn("%s Missing emotional_function (recommended: setup/rupture/resolution)" % prefix)
	
	# Validate dimensions
	if data.has("scroll_width"):
		var sw: int = data.scroll_width
		if sw < 320 or sw > 960:
			_warn("%s scroll_width %d outside recommended range 320-960" % [prefix, sw])
	
	if data.has("ground_y"):
		var gy: int = data.ground_y
		if gy < 100 or gy > 160:
			_warn("%s ground_y %d outside recommended range 100-160" % [prefix, gy])
	
	# Validate interactables
	if data.has("interactables"):
		if not data.interactables is Array:
			_error("%s 'interactables' must be an array" % prefix)
		else:
			for j in data.interactables.size():
				_validate_interactable(area_id, data.get("id", str(index)), j, data.interactables[j])


func _validate_interactable(area_id: String, moment_id: String, index: int, data: Dictionary) -> void:
	var prefix := "[%s.%s.interactable[%d]]" % [area_id, moment_id, index]
	
	# Required fields
	if not data.has("id"):
		_error("%s Missing required field: id" % prefix)
	else:
		if data.id in all_interactable_ids:
			_error("%s Duplicate interactable id (must be globally unique): %s" % [prefix, data.id])
		else:
			all_interactable_ids.append(data.id)
		prefix = "[%s]" % data.id
	
	if not data.has("text"):
		_error("%s Missing required field: text" % prefix)
	
	if not data.has("x") or not data.has("y"):
		_error("%s Missing position (x, y)" % prefix)
	
	# Validate type
	if data.has("type"):
		if not data.type in VALID_INTERACTABLE_TYPES:
			_error("%s Invalid type '%s'. Must be: %s" % [
				prefix, data.type, ", ".join(VALID_INTERACTABLE_TYPES)
			])
	
	# Validate stat_deltas
	if data.has("stat_deltas"):
		if not data.stat_deltas is Dictionary:
			_error("%s 'stat_deltas' must be an object" % prefix)
		else:
			for stat_name in data.stat_deltas:
				if not stat_name in VALID_STATS:
					_error("%s Invalid stat key '%s'. Must be: %s" % [
						prefix, stat_name, ", ".join(VALID_STATS)
					])
				else:
					var delta: int = data.stat_deltas[stat_name]
					if delta < -20 or delta > 20:
						_warn("%s stat_delta '%s: %d' outside recommended range -20 to +20" % [
							prefix, stat_name, delta
						])


## Check if a scene file exists (handles export remapping)
func _scene_exists(path: String) -> bool:
	# In exports, .tscn files get remapped to .scn
	if FileAccess.file_exists(path):
		return true
	# Check for .remap file (indicates the scene was exported)
	if FileAccess.file_exists(path + ".remap"):
		return true
	# Check if ResourceLoader can find it
	return ResourceLoader.exists(path)


func _error(msg: String) -> void:
	errors.append(msg)


func _warn(msg: String) -> void:
	warnings.append(msg)


func _print_results() -> void:
	print("")
	print("╔══════════════════════════════════════════╗")
	print("║       MOMENT DATA VALIDATION             ║")
	print("╠══════════════════════════════════════════╣")
	
	if errors.is_empty() and warnings.is_empty():
		print("║  ✅ All moment data valid                ║")
	else:
		if not errors.is_empty():
			print("║  ❌ ERRORS: %d                           ║" % errors.size())
			for error in errors:
				push_error("[MomentValidator] " + error)
				print("║  • " + error.substr(0, 38))
		
		if not warnings.is_empty():
			print("║  ⚠️  WARNINGS: %d                        ║" % warnings.size())
			for warning in warnings:
				push_warning("[MomentValidator] " + warning)
	
	print("╚══════════════════════════════════════════╝")
	print("")
