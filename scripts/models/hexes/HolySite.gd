class_name HolySite extends HexType

const MAX_TEXTURES = 1
static var numInstance : int = 0
var instanceNum : int 

func _init() -> void:
	super("holySite")
	numInstance += 1
	self.instanceNum = numInstance
	
func getTextureNumber() -> String:
	return str(self.instanceNum % self.MAX_TEXTURES + 1)
