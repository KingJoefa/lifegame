extends Node
## Startup controller - loads main menu on game start


func _ready() -> void:
	# Small delay to ensure autoloads are ready
	await get_tree().process_frame
	GameManager.return_to_menu()
