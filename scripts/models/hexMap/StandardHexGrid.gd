class_name StandardHexGrid extends HexGridMap

var gridSize = 5

func _init(thisGridSize : int) -> void:
	self.gridSize = thisGridSize

func generateGrid() -> void:
	var upperBound : int = floor(gridSize/2.0) + 1
	var lowerBound : int = -1 * ceil(gridSize/2.0) + 1
	
	for x in range(lowerBound, upperBound, 1):
		for y in range(lowerBound, upperBound, 1):
			
			var metaCoords : Vector2i = Vector2i(x,y)
			var tileCoords = metaToReal(metaCoords)
			var tile = buildHex("desert", tileCoords, metaCoords)
			self.add_child(tile)
			tile.set_owner(self)
			tile.toggleLabel()
