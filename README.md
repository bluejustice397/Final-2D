# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
1. I had an issue with my kick where the nothing would happen if I kicked an objected. My first thought was that either the attack duration or the force applied during the kick was too short/weak. So I edited the values of the _lifetime float that controls the kick duration and _kickamount the vector3 that holds the force values, separately. But editing those variables did not fix the issue. Then, in one last attempt I ran the scene while both values were edited at the same time and still nothing, so I pivoted. I went into the script of the KickAttack and added a debug.log() method to the OnTriggerEnter2D method to test whether or not the hitbox on the kick was activated; if the hitbox was activated, then the I wrote the debug.log to write to the console, the name of the gameObject inside the trigger. I ran the scene again and when I kicked an object nothing was written to the console. Not sure what else to do, I got someone else to help me and long story short, I'm an idiot. When I set up the kickLeft and kickRight objects for the kick's hitboxes I setup kickRight on the left of the player and kickLeft on the right of the player. So whenever I kicked facing one direction the hitbox gameObject was activating on the wrong side. With the issue now identified, I moved the kickLeft and Right gameobjects to their correct positions and the kick worked as intended.


### Milestone 2
2. I had an issue with disabling the explosion vfx, where the animation would play infinitely instead of being destroyed. But the solution clicked instantly when I looked at the inspector. I noticed the (clone) text next to the explosion vfx object and realized that my the timedDestory script was attempting to destroy the parent explosionvfx object instead of the child (clone). So to correct the script I created a new private gameObject called _boomClone inside the Kickable class where the exlode() method was. Then inside of explode I set _boomclone = to the instantiated child object that is created when the method runs. This fixed the issue because, now instead of trying to disable the parent vfx object, it will disable the object set to _boomclone instead.

## Playtesting Reports
### Milestone 1
#### Report 1
1. To David S R. "Everything appears to be working fine. The only bug I noticed is that the animations play really fast."

#### Report 2
2. To sam205 "I like the sprites you used for the level and the features seem to be working for the most part. But timer text doesn't stop zero, and the collision is a bit wonky. I've been able to clip through the walls and platforms. 

### Milestone 2
#### Report 1
1. To David S R. "All the features work mostly fine, but there's an occasional bug with the jump, where if you jump into a wall and then touch the ground you can't jump anymore.

#### Report 2
2. To Liu1X "I like the animations you used for the Cat and the sprites you used for the level. "I didn't encounter any bugs so, looks good."

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)