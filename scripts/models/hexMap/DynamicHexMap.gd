class_name DynamicHexMap extends HexGridMap

var mapData : Dictionary[Vector2i, HexType]

func _init(thisDictionary : Dictionary[Vector2i, HexType]) -> void:
	
	self.mapData = thisDictionary
	
func generateGrid():
	for key in self.mapData:
		var tile : Hex = buildHex(self.mapData[key], metaToReal(key), key)
		
		self.add_child(tile)
		tile.set_owner(self)
		
		tile.toggleLabel()
		
	
