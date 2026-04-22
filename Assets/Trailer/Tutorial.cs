/*
Camera recorder tutorial

Reminder
-------
Use 'PageUp', 'PageDown', and 'Home' (from the DebugKeys object) to move between scenes during gameplay!!!

Set Up
-------
First you want to open up the recorder!
-Go to the tool bar at the top and select Window -> General -> Recorder -> Recorder Window
-This should open up the Recorder tab, this is what you will use to record

-The settings should be set up already, but if it looks like they aren't there do this!
*    -Press "Add Recorder" and Select "Movie". Make sure the settings at the top are as follows:
*        Exit Play Mode (Ticked)
*        Recording Mode (Manual)
*        Playback (Constant)
*        Target FPS (60)
*        Cap FPS (Ticked)

*    -The settings underneath should say
*        Input
*        -----
*        Source (Targeted Camera)
*        Camera (Tagged Camera)
*        Tag ("CameraTarget")
*        Output Resulotion (FHD - 1080p)
*        Aspect Ratio (16:9 (1.7778))
*        Flip Vertical (Not Ticked)

*        Output Format
*        -------------
*        Encoder (Unity Media Encoder)
*        Codec (H.264 MP4)
*        Encoding quality (High)
*        Include Audio (Not Ticked) -> If this is ticked it will not record, due to FMOD

*        Output File
*        -----------
*        File Name (Whatever you want it to be) dont touch the wild cards settings to the right, idk what it does
*        Path (Somewhere you wont forget, you can put it in the project or elsewhere with the "..." to the right)
*        Take Number (that's just how many recordings you've done)

If the settings look fine, Continue
-----------------------------------
-If you go to the "Game" tab at the top to look at game view you can see directly underneath there is "Display 1" this is important!
-Make sure you have 2 "Game" tabs open, one that has "Display 1" and the other "Display 2" underneath, and put them on different screens
-To open another "Game" tab right click on your current "Game" or "Scene" tab, then go to Add Tab -> Game

-"Display 1" is your gameplay view. So you can still see while playing the game
-"Display 2" is your recording camera view, and will show what is being recorded.

That should be it for set up!

IF YOU WANT TO FILM FROM THE PLAYER CAMERA POV
-----------------------------------------------
Change Theis settings:
        -Source (Game View) :)
-and it should film from the player POV, you wont need an additional game tab, or second display, or any additional cameras

SOMETHING YOU NEED TO BE AWARE OF!
----------------------------------
-Because FMOD is sort of rubbish, it doesn't work with the recorder, so you wont have sound :/
BUT!
-what you can do, is use OBS studio to record sound at the same time, that way you will have the sound and the video :)

Cameras
-------

We have 2 types of cameras, Static and Moving.
-You will find these in the "Trailer" folder in the assets folder (same folder as this tutorial)

Static Camera:
-This camera you can just place anywhere and they won't move
-You can also place them in the hierarchy of objects, for example on a robot's head, and it will move with that object.
-There is an option in the "SuperSimpleLookAtScript" that you can toggle, and it will follow an actor that you give it.
-(If you want it to follow the player, dont put "User" in the box, give it the player skin inside the user. User is an empty object, so it wont follow the player)

Moving Camera:
-There is also a toggle in the moving camera script that will make the camera follow a given object!

-There are a few parts to this but stick with me!
-For the moving camera you need to place checkpoints, and then add them into the array in the script.
-It will follow these checkpoints in order, and then restart to the first checkpoint.
-You might want to put the camera in the same place as the first checkpoint, or it will move from its first space, to the checkpoint, but not use the starting space as a checkpoint.

-You can make it "ping pong", so when it gets to the end of the checkpoints, it will go backwards, ping ponging between the first and last checkpoints.

-Additionally you can toggle lerp, which will smooth out the movement when approaching checkpoints. 
(Remember to lower speed when using lerp, it will go faster!)
 
-Please make sure you only have 1 camera at a time, or it will be confused about which to record with.

Once you are ready to record
----------------------------

-You can start recording 1 of 2 ways:
    -Press the "Start Recording" button on the "Recorder" tab, this will automatically start the game, and start recording at the same time.
    -Press play, and when everything is in position, then press the "Start Recording" button on the "Recorder" tab. But be aware if you have a moving camera, it will start moving after you press play, so may not be in place!

    -If you want the camera to follow a player, start the game first, pause the game, and then toggle the look at actor bool and give it the player in the LookAtActor object input. and then continue the game.


 If you need help or anything feel free to message me,
David
 
 */
