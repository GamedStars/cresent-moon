class_name WarlordUnit extends Unit

const UNIT_LIMIT : int = 7

func _init() -> void:
	
	super("warlord")
	self.position = Vector3(0,0.125,0)
	#rotate(Vector3(1,0,0), deg_to_rad(180))
	self.mesh = load("res://3dModels/pieces/unit/" + self.character + ".obj")
	
func getUnitLimit() -> int:
	return UNIT_LIMIT
	
	
	
