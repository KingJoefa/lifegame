extends Node
## MomentData Autoload
## Data-driven moment definitions loaded from JSON.
## Scenes are built from data, not hardcoded.

signal data_loaded
signal moment_loaded(moment_id: String)

## Loaded data
var areas: Dictionary = {}
var current_area_data: Dictionary = {}
var current_moment_data: Dictionary = {}

## Data file path
const DATA_PATH: String = "res://data/moments/"


func _ready() -> void:
	_load_all_area_data()


## Load all area JSON files
func _load_all_area_data() -> void:
	var dir := DirAccess.open(DATA_PATH)
	if not dir:
		push_warning("[MomentData] No data directory found at %s, using defaults" % DATA_PATH)
		_load_default_data()
		return
	
	dir.list_dir_begin()
	var file_name := dir.get_next()
	while file_name != "":
		if file_name.ends_with(".json"):
			var area_id := file_name.get_basename()
			var data := _load_json(DATA_PATH + file_name)
			if not data.is_empty():
				areas[area_id] = data
				print("[MomentData] Loaded area: %s" % area_id)
		file_name = dir.get_next()
	dir.list_dir_end()
	
	if areas.is_empty():
		_load_default_data()
	
	data_loaded.emit()


## Load a single JSON file
func _load_json(path: String) -> Dictionary:
	if not FileAccess.file_exists(path):
		return {}
	
	var file := FileAccess.open(path, FileAccess.READ)
	if not file:
		push_error("[MomentData] Failed to open: %s" % path)
		return {}
	
	var json := JSON.new()
	var error := json.parse(file.get_as_text())
	file.close()
	
	if error != OK:
		push_error("[MomentData] JSON parse error in %s: %s" % [path, json.get_error_message()])
		return {}
	
	return json.get_data()


## Load default embedded data (fallback)
func _load_default_data() -> void:
	print("[MomentData] Loading embedded default data")
	areas["home"] = _get_home_data()


## Get moment data by area and index
func get_moment(area_id: String, moment_index: int) -> Dictionary:
	if not areas.has(area_id):
		push_error("[MomentData] Unknown area: %s" % area_id)
		return {}
	
	var area := areas[area_id] as Dictionary
	var moments := area.get("moments", []) as Array
	
	if moment_index < 0 or moment_index >= moments.size():
		push_error("[MomentData] Invalid moment index %d for area %s" % [moment_index, area_id])
		return {}
	
	current_area_data = area
	current_moment_data = moments[moment_index]
	moment_loaded.emit("%s_%d" % [area_id, moment_index])
	
	return current_moment_data


## Get area metadata
func get_area(area_id: String) -> Dictionary:
	return areas.get(area_id, {})


## Get overcome data for an area
func get_overcome(area_id: String) -> Dictionary:
	if not areas.has(area_id):
		return {}
	return areas[area_id].get("overcome", {})


## Get total moments in an area
func get_moment_count(area_id: String) -> int:
	if not areas.has(area_id):
		return 0
	return areas[area_id].get("moments", []).size()


## Get interactables for current moment
func get_interactables() -> Array:
	return current_moment_data.get("interactables", [])


## Embedded default data for Home area (fallback if JSON missing)
func _get_home_data() -> Dictionary:
	return {
		"id": "home",
		"display_name": "Home",
		"ages": "0-18",
		"theme": "The safety we must eventually leave behind",
		"total_memories": 9,
		"max_kept": 3,
		"overcome_scene": "res://scenes/areas/home/overcome_letting_go.tscn",
		
		"moments": [
			{
				"id": "morning_light",
				"name": "Morning Light",
				"scene_width": 320,
				"scroll_width": 480,
				"ground_y": 140,
				"player_start_x": 40,
				"emotional_tone": "Safety, innocence",
				"palette": {
					"dominant": "#D4A574",
					"accent": "#87ABCC",
					"mood": "Safe, drowsy"
				},
				"interactables": [
					{
						"id": "home_1_bed",
						"type": "examine",
						"name": "Bed",
						"x": 100,
						"y": 130,
						"width": 48,
						"height": 24,
						"color": "#8E7760",
						"text": "Everything felt so big back then.",
						"stat_deltas": {"curiosity": 5}
					},
					{
						"id": "home_1_window",
						"type": "examine",
						"name": "Window",
						"x": 200,
						"y": 80,
						"width": 32,
						"height": 48,
						"color": "#F2E6C8",
						"text": "The morning light made everything feel magical.",
						"stat_deltas": {"focus": 5},
						"trigger_effect": "particles_light"
					},
					{
						"id": "home_1_toybox",
						"type": "examine", 
						"name": "Toy Box",
						"x": 300,
						"y": 135,
						"width": 32,
						"height": 20,
						"color": "#B37D54",
						"text": "My first treasures. Each one held a universe of stories.",
						"stat_deltas": {"curiosity": 10}
					}
				],
				"ambient": {
					"particles": "dust_motes",
					"particle_count": 20
				}
			},
			{
				"id": "kitchen_warmth",
				"name": "Kitchen Warmth",
				"scene_width": 320,
				"scroll_width": 560,
				"ground_y": 140,
				"player_start_x": 40,
				"emotional_tone": "Belonging, nourishment",
				"palette": {
					"dominant": "#DAA520",
					"accent": "#E88D4B",
					"mood": "Nourishing"
				},
				"interactables": [
					{
						"id": "home_2_table",
						"type": "examine",
						"name": "Table",
						"x": 150,
						"y": 125,
						"width": 64,
						"height": 32,
						"color": "#806250",
						"text": "The smell of toast still brings me back to these mornings.",
						"stat_deltas": {"relationships": 5}
					},
					{
						"id": "home_2_parent",
						"type": "approach",
						"name": "Parent",
						"x": 280,
						"y": 100,
						"width": 20,
						"height": 64,
						"color": "#9B8AA6",
						"text": "A warm presence, always nearby.",
						"stat_deltas": {"relationships": 10},
						"trigger_effect": "warmth_glow"
					},
					{
						"id": "home_2_drawings",
						"type": "examine",
						"name": "Fridge Drawings",
						"x": 400,
						"y": 90,
						"width": 40,
						"height": 80,
						"color": "#C0C0C0",
						"text": "I was so proud of these. They said I'd be an artist.",
						"stat_deltas": {"curiosity": 5, "reputation": 5}
					}
				],
				"ambient": {
					"particles": "steam",
					"particle_count": 10
				}
			},
			{
				"id": "backyard_discovery",
				"name": "Backyard Discovery",
				"scene_width": 320,
				"scroll_width": 640,
				"ground_y": 140,
				"player_start_x": 40,
				"emotional_tone": "Wonder, first exploration",
				"palette": {
					"dominant": "#5D8857",
					"accent": "#87ABCC",
					"mood": "Curious"
				},
				"interactables": [
					{
						"id": "home_3_garden",
						"type": "examine",
						"name": "Garden",
						"x": 140,
						"y": 135,
						"width": 64,
						"height": 16,
						"color": "#6B5233",
						"text": "Life was so simple and fascinating. Every bug was a discovery.",
						"stat_deltas": {"curiosity": 10}
					},
					{
						"id": "home_3_fence",
						"type": "approach",
						"name": "Fence",
						"x": 350,
						"y": 110,
						"width": 100,
						"height": 60,
						"color": "#8E7050",
						"text": "The edge of my known world. What wonders lay beyond?",
						"stat_deltas": {"curiosity": 5}
					},
					{
						"id": "home_3_treehouse",
						"type": "examine",
						"name": "Treehouse",
						"x": 520,
						"y": 70,
						"width": 80,
						"height": 100,
						"color": "#6B4F2E",
						"text": "One day I'd be brave enough to climb all the way up.",
						"stat_deltas": {"focus": 5, "curiosity": 5}
					}
				],
				"ambient": {
					"particles": "leaves",
					"particle_count": 15
				}
			}
		],
		
		"overcome": {
			"id": "letting_go",
			"name": "Letting Go",
			"metaphor": "Releasing childhood to move forward",
			"max_keep": 3,
			"instruction": "Choose 3 memories to keep with you.",
			"palette": {
				"background": "#14121A",
				"selected": "#FFFFB3",
				"faded": "#4A4A5A"
			}
		}
	}
