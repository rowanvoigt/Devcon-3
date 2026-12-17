# Protoype Information:
## Objective Statement
Can we make a golf sim that has a focus on verticality and have it offer a unique challenge.

## Design Rationale
"How could a golf game be designed with verticality in mind?"
Our game is based on golf. Golf is a game where you try to hit the ball to the end of a course, while focusing on getting the lowest score as possible by hitting the ball the least amount of times. In our game, the more movements the player makes, the higher their score will be. Most golf courses feature little to no verticality, with there only really being small hills. We thought it would be way more enjoyable to be shooting for height, not just distance, turning it into physics based quasi-platformer.

# Mechanics and Gameplay:
## Hitting the ball
The player can use their movement keys to move the ball in any direction, and can use the space bar to launch the ball in the sky. The ball will also roll on surfaces, especially downhill.

## Challenges:

The goal is to make it to the end of the course, but the challenge is that the player must do it in as little movements as possible. The player has to navigate through a section of platforms, past obstacles blocking the path, and over gaps between areas. The player also has to avoid falling off the map.

## Winning the Game
Once the player makes it to the platform at the end, the player will have completed the course. It will keep track of how many times they moved the ball, so players can beat their own records.

## Player Experience
The player will have to think about where they choose to move the ball to, and how much power they use to launch the ball. Having bad positioning or using too much force when moving the ball could end up getting you stuck in an area where you will have to use extra moves to progress. It will force the player to strategize about where they wish to go next.

# Iterations and Feedback:
## Iteration 1
<img width="2530" height="1256" alt="image" src="https://github.com/user-attachments/assets/456a1110-caba-447a-b141-6c0ae10837c2" />

The ball was simply a player controller, and did not have any rolling mechanics. The prototype was simply a way of testing if the layout of the map worked with our mechanic concepts, and if the mechanics worked well with our idea of verticality.
<img width="1428" height="961" alt="image" src="https://github.com/user-attachments/assets/f89cd972-8940-45bb-8f52-cadc46a59a62" />

### Feedback and Changes for Iteration 1
"Understanding that it is a Golf Game, it does not feel like a Golf Game and definitely needs some work. Not feeling like a Golf Game is definitely fine, but it definitely should have used it as a Base."
-> Added some golf aesthetics, including more visuals and audio. Made the golf ball roll properly.

"It was incredibly difficult telling where to go in the level. Perhaps a Marker or UI Minimap would help"
-> Added an extra camera angle that will show the entire map

"In regards to the Objective Statement, I don't think the current prototype answers the question as there isn't much challenge to the track / obstacle course, and the fact that you could technically bypass the whole level as well"
-> Capped the jump height and made it so the player must be touching an object to jump. Added more obstacles for the player to dodge.

## Iteration 2
The ball had rotation and physics, more obstacles were blcking the players path, movement was smoothed out, the course and ball were textured to properly portray the game as a golfing sim, and the final goal was moved to a different location to allow for the physics of the ball to be used properly.
<img width="1919" height="870" alt="image" src="https://github.com/user-attachments/assets/36369153-0676-4196-9008-9b87e19e7db0" />


# Sourcing:

Golf ball texture from https://assetstore.unity.com/packages/3d/props/free-sport-balls-293937 | Placeholder: https://www.pngfind.com/mpng/Jhomm_golf-ball-png-download-image-transparent-png/ and edited it to wrap around a sphere as texture

Obstacle Material: https://assetstore.unity.com/packages/2d/textures-materials/wood/yughues-free-wooden-floor-materials-13213

Grass / Course Floor: https://antxxnassets.itch.io/lowpoly-minigolf-kit-free
Wind Sound Effect from: https://pixabay.com/users/dragon-studio-38165424

Golf Ball Sound effect from: https://www.youtube.com/watch?v=iw5YWzGUMPc

Hitting enemy sound from: https://www.youtube.com/watch?v=OZdIbJZdSZw

Background Music from: https://pixabay.com/music/video-games-game-176807/
