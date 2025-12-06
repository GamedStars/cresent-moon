@abstract class_name HexGridMap extends Node3D

@export var circumcircleRadius: float = 1.00

var heightBetweenHexes : float = sqrt(3) * circumcircleRadius
var widthBetweenHexes : float = circumcircleRadius * 1.5

@abstract func generateGrid()

func buildHex(hexType : HexType, thisPosition:Vector2, metaPostion:Vector2i) -> Hex:
	return Hex.new(hexType, thisPosition, metaPostion)
	
func metaToReal(metaPosition : Vector2i) -> Vector2:
	var tileCoords : Vector2 = Vector2.ZERO
	tileCoords.x = metaPosition.x * widthBetweenHexes * -1
	tileCoords.y = metaPosition.y * heightBetweenHexes
	tileCoords.y += metaPosition.x * (heightBetweenHexes/2)
	return tileCoords
