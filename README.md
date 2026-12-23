@ -1,2 +1,83 @@
# Unity Slot Game Assignment
A compact 2D top-down pixel-art casino game built in Unity where the player walks around a single-room casino floor, hops onto open slot machine stools, manages a gold wallet, and plays an interactive three-reel slot machine overlay.

### World & Visual Design


The game uses a retro 16-bit top-down RPG aesthetic with a single enclosed rectangular casino interior (~26 × 15 tiles) separated into distinct visual zones:
Entrance (Bottom Centre)
Bar & Lounge (Top Right)
Slot Floor (Left — Red Carpet)
Table Games (Right — Blue Carpet)

### Core Gameplay Loop & Economy

The player starts with 100 G displayed in the HUD and interacts with the casino through a tight six-step loop:

Explore: Walk freely across the casino floor in 4- or 8-directional movement (diagonalMove toggle) with velocity-based 2D physics.

Approach: Entering a playable machine's trigger zone displays a world-space "Press E to Play" prompt.

Sit Down: Pressing E locks movement, temporarily disables physics collisions, turns the player's idle animation to face the machine, and arcs them onto the stool with a parabolic hop before opening the slot UI.

Place Bet: Choose Bet 10G, Bet 50G, or Bet 100G (buttons above the current balance automatically disable). Gold deducts immediately and the status text prompts "Pull the Lever".

Pull Lever & Spin: Clicking the transparent lever handle flips the lever sprite down briefly and spins all three reels inside clipped RectMask2D windows, braking smoothly left-to-right via cubic ease-out.

Payout or Exit: Matching three identical symbols pays out directly into the wallet and updates the HUD automatically. Clicking Exit (or pressing Esc when not spinning) refunds any unpulled bet, closes the UI, and hops the player back onto the floor.

**PlayerMovement.cs** Handles Rigidbody2D movement, Animator Blend Tree updates, movement locking, and SitOnSeat / StandUp hop coroutines.

**SlotMachineInteractable.cs**	Each playable slot machine	
Manages the proximity Trigger2D, prompt toggle, facing direction, and callback handoff between PlayerMovement and the shared UI.

**PlayerWallet.cs**		
Stores CurrentGold (default 100), provides atomic TrySpend and AddGold methods, and broadcasts OnGoldChanged events.

**WalletUI.cs**	HUD Gold Text	
Listens to PlayerWallet.OnGoldChanged and formats the live balance as "{amount} G".

**SlotMachineController.cs**	Slot Machine UI Panel	
Runs the Bet → Lever → Spin → Payout state flow, button availability, lever animation toggle, status messages, and early-exit bet refunds.

**SlotReel.cs**	Each of the 3 reel windows	
Loops 4 icons continuously using Mathf.Repeat conveyor-belt math and brakes onto the chosen symbol index with cubic ease-out.


## To Run WebGL Build
Directly from Unity Editor 

1. Open the project in **Unity 6+**.
2. Go to **File → Build Profiles** (or **File → Build Settings** on earlier versions) and select **Web / WebGL**.
3. Click **Build and Run** — Unity will compile the project and launch a local server automatically.

The WebGL Build is under the Build/WebGL folder of the Repo,
1. Open a terminal or command prompt inside the WebGL build folder:
   ```bash
   cd path/to/WebGL-Build
   ```
2. Start a local server:
   ```bash
   # Windows
   python -m http.server 8000

   # macOS / Linux
   python3 -m http.server 8000
   ```
3. Open your browser and go to:
   ```text
   http://localhost:8000
   ```

Also I have made and deployed the build to : https://vghosts.github.io/Unity-Slot-Game-Assignment/

## Bonus
I Guess a Complete Casino Environment where people are playing, attending to bar, or just resting on the couch sets up a nice world for the game to be set in, rather than just a screen with minigame, and ofcourse being able to walk around the place in 2D isometric is an added bonus.
Ofcourse a Simple Opening Dialogue from the Casino Manager just helps set up the world.
NPCs idling Brings single-frame sprites to life using a randomized breathing bob and turning.
Roaming waiters Waits at the bar, picks a random non-repeating table or slot route via custom waypoints, pauses to serve, and walks back in reverse—with a subtle walk bob, directional sprite flip.
Bar stools & lounge sofas are interactable so the player can hop onto non-gambling seats, and just sit and enjoy.


## Thought Process or Approach
Well I kinda had a casino in mind, when I read the Assignment, immediately. and upon checking the provided assets, I knew pixel art and isometric space would work well, so I made a simple blockout of the casino in photoshop, and then chose the assets accordingly.
After that I proceeded with the character animations and movements, then the Interactables and the ability to Sit on a Slot Machine.
then I made the Casino Environment from blockout to real, used extra sprites for that.
then came the UI and making the actual slot machine, Its Reel animation, Icon Placements, Interactions and RNG.
Next was the player Wallet, and UI for that.
and Finally the linking for the wallet and SlotMachine.