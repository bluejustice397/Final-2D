# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
1. I had an issue with my kick where the nothing would happen if I kicked an objected. My first thought was that either the attack duration or the force applied during the kick was too short/weak. So I edited the values of the _lifetime float that controls the kick duration and _kickamount the vector3 that holds the force values, separately. But editing those variables did not fix the issue. Then, in one last attempt I ran the scene while both values were edited at the same time and still nothing, so I pivoted. I went into the script of the KickAttack and added a debug.log() method to the OnTriggerEnter2D method to test whether or not the hitbox on the kick was activated; if the hitbox was activated, then the I wrote the debug.log to write to the console, the name of the gameObject inside the trigger. I ran the scene again and when I kicked an object nothing was written to the console. Not sure what else to do, I got someone else to help me and long story short, I'm an idiot. When I set up the kickLeft and kickRight objects for the kick's hitboxes I setup kickRight on the left of the player and kickLeft on the right of the player. So whenever I kicked facing one direction the hitbox gameObject was activating on the wrong side. With the issue now identified, I moved the kickLeft and Right gameobjects to their correct positions and the kick worked as intended.


### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
1. To David S R. "Everything appears to be working fine. The only bug I noticed is that the animations play really fast."

#### Report 2
1. To sam205 "I like the sprites you used for the level and the features seem to be working for the most part. But timer text doesn't stop zero, and the collision is a bit wonky. I've been able to clip through the walls and platforms. 

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)