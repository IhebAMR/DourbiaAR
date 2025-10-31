ImageTrakingHandler:

script that helps detect images using the Unity AR Core and helps attache anchors to them.(read comments on the script).
(has a trinagulation method(3 anchors method) for image anchors only !)

LogResult:

script that helps detect objects using the Neantic API and draws outlines and labels on the the detected object.

SemanticQuary:

script that uses Neantic API to read all the semantic channels on the screen and draws a texture with a given color on top of it.
the sementic material(_material) uses a custom shader(Semantic Shader)
the channels you chose in the editor should match specific channel names on the api (expl: ground , not Ground)


Traker:

script not used currently but made inorder to help merge image anchors and object anchors to create the three point coordinate system(the triangulation method) 

