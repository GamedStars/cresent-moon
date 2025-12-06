@abstract class_name HexType

var type :  String

func _init(thisType : String):
	self.type = thisType
	
@abstract func getTextureNumber() -> String

func getType() -> String:
	return self.type

func getTextureName() -> String:
	return getType() + getTextureNumber()
