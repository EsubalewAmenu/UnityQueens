// Re-render the established Queens icon geometry at Apple's native 1024px size.
import AppKit
import ImageIO
import UniformTypeIdentifiers
let size = 1024
let context = CGContext(data:nil,width:size,height:size,bitsPerComponent:8,bytesPerRow:size*4,space:CGColorSpaceCreateDeviceRGB(),bitmapInfo:CGImageAlphaInfo.noneSkipLast.rawValue)!
context.translateBy(x:0,y:1024);context.scaleBy(x:2,y:-2)
func color(_ r:CGFloat,_ g:CGFloat,_ b:CGFloat)->NSColor { NSColor(srgbRed:r/255,green:g/255,blue:b/255,alpha:1) }
for (rect,fill) in [(CGRect(x:0,y:0,width:256,height:256),color(202,181,234)),(CGRect(x:256,y:0,width:256,height:256),color(248,181,157)),(CGRect(x:0,y:256,width:256,height:256),color(166,210,192)),(CGRect(x:256,y:256,width:256,height:256),color(173,196,235))] { context.setFillColor(fill.cgColor);context.fill(rect) }
context.setFillColor(color(102,66,181).cgColor)
context.addPath(CGPath(roundedRect:CGRect(x:98,y:92,width:316,height:329),cornerWidth:50,cornerHeight:50,transform:nil));context.fillPath()
context.setFillColor(NSColor.white.cgColor)
context.move(to:CGPoint(x:148,y:177))
for point in [CGPoint(x:209,y:231),CGPoint(x:256,y:141),CGPoint(x:303,y:231),CGPoint(x:364,y:177),CGPoint(x:345,y:304),CGPoint(x:167,y:304)] { context.addLine(to:point) }
context.closePath();context.fillPath();context.fill(CGRect(x:167,y:322,width:178,height:28))
let output = CGImageDestinationCreateWithURL(URL(fileURLWithPath:CommandLine.arguments[1]) as CFURL, UTType.png.identifier as CFString, 1, nil)!
CGImageDestinationAddImage(output, context.makeImage()!, nil)
assert(CGImageDestinationFinalize(output))
