class_name Hex extends MeshInstance3D

var hexType : HexType
var metaPosition : Vector2i
var label : Label3D

func _init(pieceType:HexType, thisPosition:Vector2, thisMetaPosition:Vector2i) -> void:
	
	self.hexType = pieceType
	self.metaPosition = thisMetaPosition
	self.position = Vector3(thisPosition.x, 0, thisPosition.y)
	self.mesh = load("res://3dModels/hexes/" + self.hexType.getTextureName() + ".obj")
	
	var my_label = Label3D.new()
	my_label.text = getName()
	my_label.translate(Vector3(0,0.5,0))
	my_label.rotate(Vector3(1,0,0), deg_to_rad(-45))
	my_label.rotate(Vector3(0,1,0), deg_to_rad(180))
	add_child(my_label)
	
	self.label = my_label
	self.label.visible = false
	
func toggleLabel() -> void:
	self.label.visible = !self.label.visible
	
func addUnit(character : Character, number : int) -> void:
	var unit : Unit = WarlordUnit.new()
	add_child(unit)
	unit.set_owner(self)
	

func getName()-> String:
	return str(self.metaPosition.x) + ", " + str(self.metaPosition.y)
	
	
	
