### Singleton and Factory Implementation:
For the singleton, I used a GameManager that tracks the current wave number. It also has a public method called KillEnemy() which the BulletManager script can call after killing an enemy. For the factory, I created an EnemySpawner that spawns enemies based on the current wave.

### Observer and State:
I created two unity events inside the GameManager called OnEnemyKilled and OnWaveStarted. The first one fires when an enemy is killed which is caught by the enemy factory when then decides if it can now spawn a new enemy based on the total enemies left. The bullet shooter script also keeps track of the enemies on the platform and stops firing when no longer needed. The OnWaveStarted fires every time a new wave starts which should allow the player to automatically start firing bullets again when the wave starts and the enemy spawner also starts spawning enemies if possible again. 

### Dirty Flag and Object Pooling:
Object pooling is added to the bullets and I've used unity's built in object pooling for this because of the time it would take to implement a custom one. For the Dirty Flag, I put this in the BulletShooter script and it only fires the bullets if there are enemies left on the platform. 

### Reused code:
- The barebones singleton is used from my weekly game engine project as it is just reusable code which I copied from the slides before. 
- The movement code is also used from an older project, but changed to fit the 2d game.
- I also checked the old submissions to remind me of how to do observer and factory, but I didn't copy those codes exactly. 
- Used the object pooling code from the weekly submission and changed it to fit this game because they both used bullets. The weekly game was 3d so I had to change some stuff to make it work in 2d. 
