@abstract class_name Unit extends MeshInstance3D

var isHovered : bool
var character : String

@abstract func getUnitLimit() -> int


func _init(thisCharacter : String) -> void:
	
	self.position = Vector3(0,0.125,0)
	self.character = thisCharacter
	#self.mesh = load("res://3dModels/pieces/unit/" + self.character.getCharacterName() + ".obj")
	self.mesh = load("res://3dModels/pieces/unit/" + self.character + ".obj")
	var area = Area3D.new()
	var collisionShape = CollisionShape3D.new()
	collisionShape.shape = mesh.create_trimesh_shape()
	area.add_child(collisionShape)
	add_child(area)
	area.mouse_entered.connect(onMouseEntered)
	area.mouse_exited.connect(onMouseExit)
	
func onMouseEntered():
	isHovered = true
		
func onMouseExit():
	isHovered = false
		
func _input(_ev):
	if Input.is_key_pressed(KEY_F) and isHovered:
		rotate(Vector3(1,0,0), deg_to_rad(180))
	
	
