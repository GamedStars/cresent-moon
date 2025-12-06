extends Node



func _ready():
	var thisMap : HexGridMap
	#thisMap = DynamicHexMap.new({ Vector2i(1,2) : "holySite" })
	#thisMap = StandardHexGrid.new(5)
	thisMap = loadMap("fertileValley")
	thisMap.generateGrid()
	
	self.add_child(thisMap)
	thisMap.set_owner(self)

func loadMap(mapName : String) -> HexGridMap:
	var thisMap : Dictionary[Vector2i, HexType] = {}
	match mapName:
		"fertileValley":
			thisMap = {
				Vector2i(-3,2) : Plains.new(),
				Vector2i(-3,1) : Quarry.new(),
				Vector2i(0,1)  : Wilderness.new(),
				Vector2i(0,0)  : HolySite.new(),
				Vector2i(0,-1) : Wilderness.new()
			}
	return DynamicHexMap.new(thisMap)
			
