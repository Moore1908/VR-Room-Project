# VR Application Development – Tutorials
Conor Moore A00331025
VR Application Development 3
BSc Software Design with Virtual Reality and Gaming (Year 3)

## 1. Overview
This repository has my work for the eight VR tutorials in the module. 

## 2. VR Project Setup
The first tutorial was about getting a project to run on the headset. I installed the XR Plugin Management and XR Interaction Toolkit packages, turned on OpenXR, imported the Assets and added an XR Origin to the scene. I also set up the input action asset. If the interaction profile is wrong or the input actions are missing, the controllers look like they work but don't respond. I went back to this checklist and made sure everytime it was working.

## 3. VR Locomotion
I set up three kinds of movement:
- Continuous move, using the left joystick
- Snap turn, using the right joystick, with continuous turn.
- Teleportation, using a teleport ray, with both teleport areas and teleport anchors.
Extension: A functioning clock to work with my timezone.
<img width="397" height="362" alt="image" src="https://github.com/user-attachments/assets/8aa5b723-40bb-4054-b551-b0c6d7003882" />

 

## 4. Grabbable Objects
I added the XR Grab Interactable component to objects so they could be picked up, thrown and dropped. I tried out the different movement types (Instantaneous, Kinematic and Velocity Tracking). I also added attach transforms so things sat naturally in the hand. Instantaneous follows the hand tightly but goes through walls. Velocity Tracking has good physics but lags a little.
<img width="416" height="378" alt="image" src="https://github.com/user-attachments/assets/c954e572-2a81-4b57-a4f3-5f2931ec484b" />

 
## 5. Sockets
Sockets are XR Socket Interactors that hold the interactable once it's dropped. I made a socket that only accepts certain objects by using Interaction Layer Masks. Then I used the socket's Select Entered event to set off when the right object went in. The sockets were fun to use and using the hats to place on your head and onto the hanger was a great learning experience for virtual reality. 
<img width="520" height="387" alt="image" src="https://github.com/user-attachments/assets/58fb33f2-c85b-47af-a379-b7b4ffedd373" />

 
## 6. Audio and Haptics
I added sound and controller vibration:
•	Spatial audio on objects, so sounds come from where the object is.
•	Sound effects on grab, drop and socket events.
•	The sounds make a big difference to how believable something feels. A short sound on hover with a stronger one on grab made objects feel and sound physical even though nothing is really there.

## 7. Activation Events
Activation means pressing the trigger while holding an object. I used the Activated event on a held object to throw a tennis ball at a racket and hit it. For the ball I hit the ball with the racket.

## 8. Direct and Ray Interactors
I gave each hand a Direct Interactor for touching nearby object sand a Ray Interactor for pointing at things far away. An Interaction Group sorted out which one is in charge, so the ray switches off while the hand is holding something up close. Having both interactors on at once caused conflicts at first but the Interaction Groups fixed this without any code.

## 9. Reflection
Before this module, most of my game development had been on 2D games and nothing got to do with 3D or Virtual Reality and I didn't expect how much VR changes the way you think about input. In VR, picking something up brings in many states, attach points, physics movement, haptics and sound, and all of them need to work together for it to feel right. The tutorial split this up so I could manage and figure out virtual reality at a beginner level. By the end I understood the XR Interaction Toolkit as a connected system. 


