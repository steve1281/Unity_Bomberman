[TOC]

----

# Housekeeping

## Unity, quick reminder of QWERTY tools:

| Command | Tool/Mode | Description |
| :--- | :--- | :--- |
| **Q** | Hand | For panning and navigating the Scene view. |
| **W** | Move | For translating (moving) objects along their X, Y, and Z axes. |
| **E** | Rotate | For rotating objects around their local or global axes. |
| **R** | Scale | For uniformly or non-uniformly scaling (stretching/resizing) objects. |
| **T** | Rect Transform | Primarily used for UI elements and 2D objects. |
| **Y** | Transform | A combination of the Move, Rotate, and Scale tools in a single gizmo. |

## Build Notes
- I am using 6000.7.0f1 LTS
- Universal Render 2D Pipeline is active
- In my notes, I  refer to panels as:

| &nbsp; Panel Name &nbsp; | &nbsp; Short Form &nbsp; | &nbsp; Description &nbsp; |
| :--- | :--- | :--- |
| &nbsp; Scene | &nbsp; **S** | &nbsp; Where you can drag objects and build 3D scene |
| &nbsp; Hierarchy | &nbsp; **H** | &nbsp;  See objects and their inheritance |
| &nbsp; Inspector | &nbsp; **I** | &nbsp; Detailed information on components for selected object &nbsp;|
| &nbsp; Project | &nbsp; **P** | &nbsp;  See resources relative to file directory |
| &nbsp; Game | &nbsp; **G** | &nbsp; Where the game is played |



# Resources
- [YouTube Video](https://www.youtube.com/watch?v=8agb6x5RpOI)
- note: this is an old video (2020.3) so we will deviate a bit
- as always, support the original author's work!

## Sprites
- Make a shallow clone of author's repo
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
PS C:\Users\steve\temp> git clone -n --depth=1 --filter=tree:0 https://github.com/zigurous/unity-bomberman-tutorial
Cloning into 'unity-bomberman-tutorial'...
remote: Enumerating objects: 1, done.
remote: Counting objects: 100% (1/1), done.
remote: Total 1 (delta 0), reused 1 (delta 0), pack-reused 0 (from 0)
Receiving objects: 100% (1/1), done.
</pre>
- Switch to temp repo
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
PS C:\Users\steve\temp> cd unity-bomberman-tutorial
PS C:\Users\steve\temp\unity-bomberman-tutorial>
</pre>
- Sparse checkout
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
PS C:\Users\steve\temp\unity-bomberman-tutorial> git sparse-checkout set --no-cone /Assets/Sprites
</pre>
- Checkout files
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
PS C:\Users\steve\temp\unity-bomberman-tutorial> git checkout
remote: Enumerating objects: 11, done.
remote: Counting objects: 100% (11/11), done.
remote: Compressing objects: 100% (10/10), done.
remote: Total 11 (delta 0), reused 5 (delta 0), pack-reused 0 (from 0)
Receiving objects: 100% (11/11), 6.66 KiB | 1.11 MiB/s, done.
remote: Enumerating objects: 90, done.
remote: Counting objects: 100% (90/90), done.
remote: Compressing objects: 100% (60/60), done.
remote: Total 90 (delta 62), reused 56 (delta 30), pack-reused 0 (from 0)
Receiving objects: 100% (90/90), 19.89 KiB | 4.97 MiB/s, done.
Resolving deltas: 100% (62/62), done.
Your branch is up to date with 'origin/main'.
</pre>
- now we have folder with author's Sprites in our temp :-)

# Create Project
- 2D, name it BomberMan; build
- [Remove Readme Assets]
- G; set to 4:3 (1440x1080) mode (standard for old time video games)

# Setup Initial Git
- Grab a pre-existing gitignore
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
PS C:\Users\steve\unity_projects> cd .\BomberMan\
PS C:\Users\steve\unity_projects\BomberMan> copy ..\Unity_Asteroids\.gitignore .
</pre>
- Init the repo
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
PS C:\Users\steve\unity_projects\BomberMan> git init
Initialized empty Git repository in C:/Users/steve/unity_projects/BomberMan/.git/
</pre>
- Add the project
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
PS C:\Users\steve\unity_projects\BomberMan> git add .
warning: in the working copy of '.gitignore', LF will be replaced by CRLF the next time Git touches it
warning: in the working copy of '.vsconfig', LF will be replaced by CRLF the next time Git touches it
...
</pre>
- Do the initial commit
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
PS C:\Users\steve\unity_projects\BomberMan> git commit -m "initial commit"
[master (root-commit) 9f66a4a] initial commit
 54 files changed, 7007 insertions(+)
 create mode 100644 .gitignore
...
</pre>
- so every often, I will add and commit.

# Move Sprites 
- A; create folder; name Sprites
- drag C:\Users\steve\temp\unity-bomberman-tutorial\Assets\Sprites into A,Sprites
- select all sprites
    - Pixels Per Unit: 16
    - Filter Mode: Point
    - Compression: None
    - [Apply]
- note some of the sprites are Multiple and some are Single
- select every image that has multiple sprites in it
    - Sprite Mode : Multiple (my default; authors was Single)
- select every image that has single sprite in it
    - Sprite Mode : Single (my default is Multiple; authors was Single)
- should be OK
- A, Sprites, Bomb
    - click Open Sprite Editor
    - grid by cell count
    - Columns: 4
    - keep empty rects
    - [Slice]
    - [Apply]
- A, Sprites, BrickDestroy
    - click Open Sprite Editor
    - grid by cell count
    - Column: 7
    - keep empty rects
    - [Slice]
    - [Apply]
- A, Sprites, ExplosionEnd
    - click Open Sprite Editor
    - grid by cell count
    - Column: 8
    - keep empty rects
    - [Slice]
    - [Apply]
- A, Sprites, ExplosionMiddle
    - click Open Sprite Editor
    - grid by cell count
    - Column: 8
    - keep empty rects
    - [Slice]
    - [Apply]
- A, Sprites, ExplosionStart
    - click Open Sprite Editor
    - grid by cell count
    - Column: 8
    - keep empty rects
    - [Slice]
    - [Apply]
- A, Sprites, PlayerBlackDeath
    - click Open Sprite Editor
    - grid by cell count
    - Column: 6
    - keep empty rects
    - [Slice]
    - [Apply]
- A, Sprites, PlayerBlueDeath
    - click Open Sprite Editor
    - grid by cell count
    - Column: 6
    - keep empty rects
    - [Slice]
    - [Apply]
- A, Sprites, PlayerRedDeath
    - click Open Sprite Editor
    - grid by cell count
    - Column: 6
    - keep empty rects
    - [Slice]
    - [Apply]
- A, Sprites, PlayerWhiteDeath
    - click Open Sprite Editor
    - grid by cell count
    - Column: 6
    - keep empty rects
    - [Slice]
    - [Apply]
- A, Sprites, PlayerBlackWalk
    - click Open Sprite Editor
    - grid by cell count
    - Column: 4 Row: 4
    - keep empty rects
    - [Slice]
    - [Apply]
- A, Sprites, PlayerBlueWalk
    - click Open Sprite Editor
    - grid by cell count
    - Column: 4 Row: 4
    - keep empty rects
    - [Slice]
    - [Apply]
- A, Sprites, PlayerRedWalk
    - click Open Sprite Editor
    - grid by cell count
    - Column: 4 Row: 4
    - keep empty rects
    - [Slice]
    - [Apply]
- A, Sprites, PlayerWhiteWalk
    - click Open Sprite Editor
    - grid by cell count
    - Column: 4 Row: 4
    - keep empty rects
    - [Slice]
    - [Apply]

# Create Tilemap
- H, Main Camera 
    - Color: Black  (so background will be black)
- A, Scenes, SampleScene; rename BomberMan
- make sure we are in S
- rclick H; 2D Object, Tilemap, Rectangular; name Indestructibles
- observe this creates Grid-Indestructibles
- observe bottom right [Open Tile Map] (press that)
- Create New Palette; name Tiles
    - [Create]
    - folder called Tiles
- drag in A, Sprites: Block, Brick, Ground, GroundShadow
    - save tile assets in Tiles
- A, Tiles: Ground and GroundShadow
    - Collider Type: None
- From Tilemap popup
- click brush, click tile
- Paint level 1:
- <img src="057-BomberMan_Layout_Level_1.png" width="400">
- author adjusts camera
    - Size : 7.5
- H, Grid, Indestructibles
    - Position: -.5 .5 0   (I had to got -.5; author used .5)
- rclick H, Grid; create 2D Object, Tilemap; name Destructibles
    - Position: -.5 .5 0   (I had to got -.5; author used .5)
    - Order In layer: 10 (above the Indestructibles, which should be 0)
- open tilemap
- Active Tilemap needs to be Destructibles
- now paint in the destructibles
- Finally, add Tilemap colliders to both Dest and Indest tilemaps
- <img src="057-BomberMan_Layout_Level_1_with_Bricks.png" width="400">


# Player
https://youtu.be/8agb6x5RpOI?t=1258
- rename H, Grid to Stage
- H; create empty; name Player
    - Position -6 5 0
    - add comp: rigid body 2d
    - angular damping: 0
    - gravity scale: 0
    - freeze rotation [x] Z
    - collision detection: continuous
    - add comp: Circle Collider 2D
    
- H, Player; create Empty; Up
    - Position 0.0625 0.4375 0
    - add comp: Sprite Renderer
    - Sprite: PlayerWhiteWalk_0
    - order in layer: 50

- dupe H, Player, Up; rename Down
    - Sprite: PlayerWhiteWalk_4
- dupe H, Player, Up; rename Left
    - Sprite: PlayerWhiteWalk_8
- dupe H, Player, Up; rename Right
    - Sprite: PlayerWhiteWalk_12
- for now, disable SpriteRenderer on  Up, Left and Right
- A; create folder; name: Scripts
- Edit Project Settings, Editor, Root namespace: BomberMan
- A, Script; create Mono, name: MovementController
- drag script onto H, Player
- open MovementController
- 7,17d
- things will be weird, input system ahas evolved
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
using UnityEngine.InputSystem;
</pre>
- need reference to Rigidbody
- (also gonna need Move reference, although author will use older technique)
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private Rigidbody2D rigidbody;

        private Vector2 direction = Vector2.down;

        private void Awake()
        {
            rigidbody = GetComponent<Rigidbody2D>();

        }

</pre>
- author made rigid public with setter/getter 
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
public Rigidbody2D rigidbody {get; private set;}
</pre>
- I don't know why; we can revise later if this exposure is needed
- add a SF for speed
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        [SerializeField] private float speed = 5f;
</pre>
- oh, he is using keycodes
- hmm. ok lets try this:
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        [SerializeField] private Key inputUp = Key.W;
        [SerializeField] private Key inputDown = Key.S;
        [SerializeField] private Key inputLeft = Key.A;
        [SerializeField] private Key inputRight = Key.D;
</pre>
- ok, in update add something like
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        if (Keyboard.current == null) return;

        // Replaces Input.GetKey(inputUp)
        if (Keyboard.current[inputUp].isPressed)
        {
            // Move up
        }
        if (Keyboard.current[inputDown].isPressed)
        {
            // Move down
        }
        if (Keyboard.current[inputLeft].isPressed)
        {
            // Move left
        }
        if (Keyboard.current[inputRight].isPressed)
        {
            // Move right
        }
</pre>
- we will adjust as I understand author's intent better
- ok, author uses Update to determine direction to move in
- and then uses FizedUpdate to move
- first lets create SetDirection
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private void SetDirection(Vector2 newDirection)
        {
            direction = newDirection;
        }
</pre>
- author has plans; adding a function to do a single assignment... bad.
- then Update
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
       private void Update()
       {
           if (Keyboard.current == null) return;

           // Replaces Input.GetKey(inputUp)
           if (Keyboard.current[inputUp].isPressed)
           {
               SetDirection(Vector2.up);
           } else if (Keyboard.current[inputDown].isPressed)
           {
               SetDirection(Vector2.down);
           } else if (Keyboard.current[inputLeft].isPressed)
           {
               SetDirection(Vector2.left);
           } else if (Keyboard.current[inputRight].isPressed)
           {
               SetDirection(Vector2.right);
           } else
           {
               SetDirection(Vector2.zero);
           }
       }
</pre>
- adjusted for the newer input system
- next, in FixedUpdate; (typical place to apply force on rigids)
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private void FixedUpdate()
        {
            Vector2 position = transform.position;
            Vector2 translation = direction * speed * Time.fixedDeltaTime;
            rigidbody.MovePosition(position + translation);
        }
</pre>
- save, unity, test
- hmm, we are getting stuck - collider badness
- author is thinking physic material. Ok doke
- A; create folder; name Physics
- A, Physics; create 2D..Physics Material 2D; name NoFriction
    - Friction: 0
    - Bounciness: 0
- H, Player
    - Material : NoFriction  (on both collider and rigidbody)
- test, we are moving around ok

# Animate Sprites
https://youtu.be/8agb6x5RpOI?t=2453
- A, Scripts; create Mono; name AnimatedSpriteRenderer
- open AnimatedSpriteRenderer
- well. sorta. Visual Studio decided to update
- so 15 minutes later, finally open to a "Whats New" page
- tldr; absolutely nothing is new. its exactly the same. thankfully.
- I miss vim. 
- 7,17d
- author know about the built in Animator in Unity. 
- we agree that it is tedious.
- he says he has a script that is easier. OK. We will try it.
- author is using InvokeRepeating
- I prefer cortouines myself. So I will do that instead
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BomberMan
{
    public class AnimatedSpriteRenderer : MonoBehaviour
    {
        [SerializeField] private float animationTime = 0.25f;

        [SerializeField] private Sprite[] animationSprites;
        [SerializeField] private Sprite idleSprite;
        [SerializeField] private bool loop = true;
        [SerializeField] private bool idle = true;

        private int animationFrame = 0;

        private SpriteRenderer spriteRenderer;
        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
        private void OnEnable()
        {
            spriteRenderer.enabled = true;
            StartCoroutine(NextFrame());
        }
        private void OnDisable()
        {
            spriteRenderer.enabled = false;
            StopAllCoroutines();

        }
        private IEnumerator NextFrame()
        {
            while (true)
            {
                yield return new WaitForSecondsRealtime(animationTime);

                animationFrame++;

                // animate the sprite here
                if (loop && animationFrame >= animationSprites.Length)
                {
                    animationFrame = 0;
                }
                if (idle)
                {
                    spriteRenderer.sprite = idleSprite;
                } else if (animationFrame >=0 && animationFrame < animationSprites.Length) 
                {
                    spriteRenderer.sprite = animationSprites[animationFrame];
                }
            }
        }
    }
}

</pre>
- I have a couple of issues with author's NextFrame code
- specifically, animationFrame should not increment if we are not looping
- drop that in the Bugs list for now
- save, unity
- drop script onto:
    - H, Player, Up
    - H, Player, Down
    - H, Player, Left
    - H, Player, Right
- for each one, assign the Idle Sprite to the same Sprite in Sprite Renderer
- if you are thinking this is more tedious than Animator ... well ... maybe
- H, Player, Up
    - Animated Sprites:
        - PlayerWhiteWalk_0
        - PlayerWhiteWalk_1
        - PlayerWhiteWalk_2
        - PlayerWhiteWalk_3
    - so like this:
    - <img src="057-Animation_Sprite_Renderer_Params.png" width="400">
    - sigh, author sets Animation Time to 1/6 (0.1666667)
    - and initially disable
- H, Player, Down
    - Animated Sprites:
        - PlayerWhiteWalk_4
        - PlayerWhiteWalk_5
        - PlayerWhiteWalk_6
        - PlayerWhiteWalk_7
    - Animation Time to 1/6 (0.1666667)
    - and initially enable
- H, Player, Left
    - Animated Sprites:
        - PlayerWhiteWalk_8
        - PlayerWhiteWalk_9
        - PlayerWhiteWalk_10
        - PlayerWhiteWalk_11
    - Animation Time to 1/6 (0.1666667)
    - and initially disable
- H, Player, Right
    - Animated Sprites:
        - PlayerWhiteWalk_12
        - PlayerWhiteWalk_13
        - PlayerWhiteWalk_14
        - PlayerWhiteWalk_15
    - Animation Time to 1/6 (0.1666667)
    - and initially disable
- open MovementController script
- add SFs for the Up, Down, Left, Right
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        [SerializeField] private AnimatedSpriteRenderer spriteRendererUp;
        [SerializeField] private AnimatedSpriteRenderer spriteRendererDown;
        [SerializeField] private AnimatedSpriteRenderer spriteRendererLeft;
        [SerializeField] private AnimatedSpriteRenderer spriteRendererRight;
        private AnimatedSpriteRenderer activeSpriteRenderer;

</pre>


... um. todo: code changes. I really need to clean up what author did here.
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
using UnityEngine;
using UnityEngine.InputSystem;

namespace BomberMan
{
    public class MovementController : MonoBehaviour
    {

        [SerializeField] private float speed = 5f;

        private Rigidbody2D rigidbody;
        private Vector2 direction = Vector2.down;
        [SerializeField] private Key inputUp = Key.W;
        [SerializeField] private Key inputDown = Key.S;
        [SerializeField] private Key inputLeft = Key.A;
        [SerializeField] private Key inputRight = Key.D;

        [SerializeField] private AnimatedSpriteRenderer spriteRendererUp;
        [SerializeField] private AnimatedSpriteRenderer spriteRendererDown;
        [SerializeField] private AnimatedSpriteRenderer spriteRendererLeft;
        [SerializeField] private AnimatedSpriteRenderer spriteRendererRight;
        private AnimatedSpriteRenderer activeSpriteRenderer;


        private void Awake()
        {
            rigidbody = GetComponent<Rigidbody2D>();
            activeSpriteRenderer = spriteRendererDown; // here? not Start?
        }
        private void Update()
        {
            if (Keyboard.current == null) return;

            // Replaces Input.GetKey(inputUp)
            if (Keyboard.current[inputUp].isPressed)
            {
                SetDirection(Vector2.up, spriteRendererUp);
            } else if (Keyboard.current[inputDown].isPressed)
            {
                SetDirection(Vector2.down, spriteRendererDown);
            } else if (Keyboard.current[inputLeft].isPressed)
            {
                SetDirection(Vector2.left, spriteRendererLeft);
            } else if (Keyboard.current[inputRight].isPressed)
            {
                SetDirection(Vector2.right, spriteRendererRight);
            } else
            {
                SetDirection(Vector2.zero, activeSpriteRenderer); // really? ok.
            }
        }
        private void FixedUpdate()
        {
            Vector2 position = transform.position;
            Vector2 translation = direction * speed * Time.fixedDeltaTime;
            rigidbody.MovePosition(position + translation);
        }
        private void SetDirection(Vector2 newDirection, AnimatedSpriteRenderer spriteRenderer)
        {
            direction = newDirection;

            spriteRendererUp.enabled = spriteRendererUp == spriteRenderer;
            spriteRendererDown.enabled = spriteRendererDown == spriteRenderer;
            spriteRendererLeft.enabled = spriteRendererLeft == spriteRenderer;
            spriteRendererRight.enabled = spriteRendererRight == spriteRenderer;

            activeSpriteRenderer = spriteRenderer;
            activeSpriteRenderer.idle = direction == Vector2.zero;


        }
    }
}

</pre>


- save, unity
- test, well it works

# Placing Bombs
- will need a prefab of a bomb
- H; create Empty; name Bomb
    - add comp: sprite renderer
        - Sprite: Bomb_0
        - Order in Layer: 30
    - add comp: rigid body 2D
        - angular drag: 0
        - gravity scale: 0
        - freeze rotation: [x] Z
        - material: ?? (why are we not setting this?)
    - add comp: circular collider 2D
        - radius: 0.4 (ah, so we dont need him greasy physics)
        - is trigger [x] (so it doesn't push the player)
        - ah, author says after we leave it, it becomes nontrigger
        - this makes sense; bomb is dropped at same square we are on
    - add comp: animated sprite renderer (script)
        - Animated Sprites:
            - Bomb_0
            - Bomb_1
            - Bomb_2
            - Bomb_3
        - idle [ ] (uncheck)
- A; create folder; name Prefabs
- drag H, Bomb to A, Prefabs
- delete H, Bomb
- A, Scripts; create Mono; name BombController
- open script
- 7,17d
- save, unity
- drag A, Scripts, BombController onto Player
- open script

<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

namespace BomberMan
{
    public class BombController : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;

        [SerializeField] private Key inputKey = Key.Space;
        [SerializeField] private float bombFuseTime = 3.0f;
        [SerializeField] private int bombAmount = 1;
        private int bombsRemaining = 0;

        private void OnEnable()
        {
            bombsRemaining = bombAmount;
        }

        private void Update()
        {
            if (Keyboard.current == null) return;
            if (bombsRemaining <=0) return;

            // Replaces Input.GetKey(inputUp)
            if (Keyboard.current[inputKey].wasPressedThisFrame)
            {
                StartCoroutine(PlaceBomb());
            }
        }

        private IEnumerator PlaceBomb()
        {
            Vector2 position = transform.position;
            position.x = Mathf.Round(position.x);
            position.y = Mathf.Round(position.y);

            GameObject bomb = GameObject.Instantiate(prefab, position, Quaternion.identity);

            yield return new WaitForSecondsRealtime(bombFuseTime);

            Destroy(bomb );  // need an explosion later
        }
    }
}

</pre>
- save, unity
- drag A, Prefabs, Bomb into H, Player, Prefab 
- test
- bomb needs to become pushable
- first add Bomb to a Layer called Bomb
- add a Layers script
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
using UnityEngine;

namespace BomberMan 
{
    public static class Layers
    {
        // Built in layers
        public const int Default = 0;
        public const int TransparentFX = 1;
        public const int IgnoreRaycast = 2;
        public const int Water = 4;
        public const int UI = 5;

        // Custom Layers
        public static readonly int Player = LayerMask.NameToLayer("Player");
        public static readonly int Bomb = LayerMask.NameToLayer("Bomb");
    }
}

</pre>
- and check in BombController for on exit
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.gameObject.layer == Layers.Bomb) 
            {
                other.isTrigger = false;
            }
        }
</pre>
- note: Author reveals that he will eventually add layers
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
Player
Stage
Bomb
Explosion
Item
</pre>
- lets add those
- and add them to Layers class
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">

        // Custom Layers
        public static readonly int Player = LayerMask.NameToLayer("Player");
        public static readonly int Stage = LayerMask.NameToLayer("Stage");
        public static readonly int Bomb = LayerMask.NameToLayer("Bomb");
        public static readonly int Explosion = LayerMask.NameToLayer("Explosion");
        public static readonly int Item = LayerMask.NameToLayer("Item");
</pre>

# Explode the Bomb
- H; create empty; name Explosion
    - add comp: Box Collider 2D
    - Is Trigger [x]
    - Size: 0.25, 0.25
    - Order in Layer: 40   
- H, Explosion; create empty; Start
    - Layer: Explosion (assume? Author doesn't say)
    - add comp: Sprite Renderer
        - Sprite: ExplosionStart_0
    - add comp: Animated Sprite Renderer (Script)
        - Idle Sprite: ExplosionStart_0
        - 8 sprites
        - ExplosionStart_0
        - ExplosionStart_1
        - ExplosionStart_2
        - ExplosionStart_3
        - ExplosionStart_4
        - ExplosionStart_5
        - ExplosionStart_6
        - ExplosionStart_7
        - Animation Time: 0.125 (1/8)
        - loop [x]
        - idle []
    - Initially, disable Sprite Renderer and Animated Sprite Renderer
- H, Explosion, Start; dupe; name Middle
    - anywhere you have ExplosionStart_? set it to ExplosionMiddle_?
- H, Explosion, Start; dupe; name End
    - anywhere you have ExplosionStart_? set it to ExplosionEnd_?
- drag H, Explosion into A, Prefabs 
- delete H, Explosion
- A, Scripts; create Mono, name Explosion
- opne script Explosion
- 7,17d
- save, unity
- A,Prefabs,Explosion
    - add comp: Explosion (script)
- open Explosion script
- add SF for each of the Animated Sprite Renderers
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        [SerializeField] private AnimatedSpriteRenderer start;
        [SerializeField] private AnimatedSpriteRenderer middle;
        [SerializeField] private AnimatedSpriteRenderer end;
</pre>
- save, unity
- assign
- back to script
- add a helper to select renderer; it will be called by another class
- make it protected, not public
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        protected void SetActiveRenderer(AnimatedSpriteRenderer renderer) 
        {
            start.enabled = renderer == start; 
            middle.enabled = renderer == middle; 
            end.enabled = renderer == end;
        }
</pre>
- we are going to programmatically rotate the explosion
- so we do not need 3 x 4 sprites
- add SetDirection
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        public void SetDirection(Vector2 direction)
        {
            float angle = Mathf.Atan2(direction.y, direction.x);
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
</pre>
- open BombController script
- add SF for explosion prefab
- actually, lets clean up while we are here
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
       [Header("Bomb")]
       [SerializeField] private GameObject prefab;
       [SerializeField] private Key inputKey = Key.Space;
       [SerializeField] private float bombFuseTime = 3.0f;
       [SerializeField] private int bombAmount = 1;
       private int bombsRemaining = 0;

       [Header("Explosion")]
       [SerializeField] private Explosion explosionPrefab;
       [SerializeField] private float explosionDuration = 1f;
       [SerializeField] private int explosionRadius = 1;

</pre>
- save , unity
- assign explosion prefab in Player
- H, Stage
    - Layer: Stage (yes to children)
- add Explosion
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
using UnityEngine;

namespace BomberMan
{
    public class Explosion : MonoBehaviour
    {
        [SerializeField] public AnimatedSpriteRenderer start;
        [SerializeField] public AnimatedSpriteRenderer middle;
        [SerializeField] public AnimatedSpriteRenderer end;


        public void SetActiveRenderer(AnimatedSpriteRenderer renderer)
        {
            start.enabled = renderer == start;
            middle.enabled = renderer == middle;
            end.enabled = renderer == end;
        }
        public void SetDirection(Vector2 direction)
        {
            float angle = Mathf.Atan2(direction.y, direction.x);
            transform.rotation = Quaternion.AngleAxis(angle * Mathf.Rad2Deg, Vector3.forward);
        }
    }
}
</pre>
- changes to
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
 {
     public class BombController : MonoBehaviour
     {
+        [Header("Bomb")]
         [SerializeField] private GameObject prefab;
-
         [SerializeField] private Key inputKey = Key.Space;
         [SerializeField] private float bombFuseTime = 3.0f;
         [SerializeField] private int bombAmount = 1;
         private int bombsRemaining = 0;

+        [Header("Explosion")]
+        [SerializeField] private Explosion explosionPrefab;
+        [SerializeField] private float explosionDuration = 1f;
+        [SerializeField] private int explosionRadius = 1;
+        [SerializeField] public LayerMask explosionLayerMask;
+
+
...
         private void OnEnable()
         {
             bombsRemaining = bombAmount;
@@ -42,10 +49,45 @@ namespace BomberMan

             yield return new WaitForSecondsRealtime(bombFuseTime);

+            position = bomb.transform.position;  // recall that bomb can be moved by players
+            position.x = Mathf.Round(position.x);
+            position.y = Mathf.Round(position.y);
+
+            Explosion explosion = Instantiate(explosionPrefab, position, Quaternion.identity);
+            explosion.SetActiveRenderer(explosion.start);
+            Destroy(explosion.gameObject, explosionDuration);
+
+            Explode(position, Vector2.up, explosionRadius);
+            Explode(position, Vector2.down, explosionRadius);
+            Explode(position, Vector2.left, explosionRadius);
+            Explode(position, Vector2.right, explosionRadius);
+
+
             Destroy(bomb );  // need an explosion later

             bombsRemaining++;
         }
...
+        private void Explode(Vector2 position, Vector2 direction, int length)
+        {
+            if (length <=0) return;
+
+            position += direction;
+
+            if (Physics2D.OverlapBox(position, Vector2.one / 2f, 0f, explosionLayerMask ))
+            {
+                return;
+            }
+
+            Explosion explosion = Instantiate(explosionPrefab, position, Quaternion.identity);
+            explosion.SetActiveRenderer(length>1?explosion.middle:explosion.end);
+            explosion.SetDirection(direction);
+            Destroy(explosion.gameObject, explosionDuration);
+
+            Explode(position, direction, length-1);
+
+
+        }
+
...
</pre>
- save all that
- make sure to assign explosion layer mask to stage; etc etc

# Destructibles
- insatiate a new object at the position of the brick when it gets destroyed
- create a prefab to represent a brick wall burning
- H; create empty; name Destructible
    - add comp: Sprite Renderer
        - Sprite: Brick
        - Order in Layer: 30
    - add comp: Box Collider 2D
    - add comp: Animated Sprite Renderer (script)
        - Idle Sprite: Brick
        - Animation Sprites: 7
        - BrickDestroy_0
        - BrickDestroy_1
        - BrickDestroy_2
        - BrickDestroy_3
        - BrickDestroy_4
        - BrickDestroy_5    
        - BrickDestroy_6
        - Animation Time:  1/6 (why not 1.7?)
        - Loop [ ]
        - Idle [ ]
    - add comp: Destructible (new script)
- open Destructible
- 7,17d
- save, unity
- drag H, Destructible into A, Prefabs    
- delete H, Destructible
- Open BombController
- add import
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
using UnityEngine.Tilemaps;
</pre>
- add SFs
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        [Header("Destructible")]
        [SerializeField] private Tilemap destructibleTiles;
        [SerializeField] private Destructible destructiblePrefab;
</pre>
- in Explode 
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
            if (Physics2D.OverlapBox(position, Vector2.one / 2f, 0f, explosionLayerMask ))
            {
                ClearDestructible(position); // <--
                return;
            }
</pre>
- need to add ClearDestructible
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private void ClearDestructible(Vector2 position)
        {
            Vector3Int cell = destructibleTiles.WorldToCell(position);
            TileBase tile = destructibleTiles.GetTile(cell);
            if (tile == null) return;

            Instantiate(destructiblePrefab, position, Quaternion.identity);
            destructibleTiles.SetTile(cell, null); 
        }
</pre>
- save, unity 
- H, Player; assign Destructibles Tiles and Prefab
- open Destructible script
- add SF
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        [SerializeField] private float destructionTime = 1f;
</pre>
- start a countdown to destruction
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private void Start()
        {
            Destroy(gameObject, destructionTime);
        }
</pre>    
    
- save, unity, test
- ok, so the destructible is working
- but, the bombs are no longer pushable?
- fixed: the layer got switched to Stage on Bomb. no idea why


# Pickups
- H; create empty; name ItemBlastRadius
    - add comp: Sprite Renderer
        - Sprite: ItemBlasRadius
        - Order in Layer: 20
    - add comp: Box Collider 2D
    - Size: .5 .5
    - Is Trigger [x]
    - add comp: Item Pickup (new script)
- dupe H, ItemBlastRadius; rename ItemExtraBomb
    - Sprite: ItemExtraBomb
- dupe H, ItemBlastRadius; rename ItemPickupSpeedIncrease
    - Sprite: ItemSpeedIncrease
- drag all those to the A, Prefabs
- open script
- so we need a way to determine which pick up it is
- I would think; layer, tag, class.  Lets see what author thinks
- nope, Enum. heh.
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
using UnityEngine;

namespace BomberMan
{
    public class ItemPickup : MonoBehaviour
    {
        [SerializeField] private ItemType type;
    }
    public enum ItemType
    {
        ExtraBomb,
        BlastRadius,
        SpeedIncrease
    }
}
</pre>
- save, unity
- A, Prefabs, ItemPickupBlastRadius
    - Type: Blast Radius
- yah, and the other two
- back to script
- detect pickup
- and now author wants to use tags
- so add a Tag class
- (author doesn't do this, cause he likes string everywhere, and is undisciplined)
- here is a copy of one I did in a different project:
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
namespace BomberMan
{
    public static class Tags
    {
        // Built-in Unity Tags
        public const string Untagged = "Untagged";
        public const string Respawn = "Respawn";
        public const string Finish = "Finish";
        public const string EditorOnly = "EditorOnly";
        public const string MainCamera = "MainCamera";
        public const string Player = "Player";
        public const string GameController = "GameController";

        // Custom Project Tags
        public const string Obstacle = "Obstacle";
        public const string Objective = "Objective";
    }
}
</pre>
- as you can see there is a Player in there.
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Tags.Player))
            {
                OnItemPickup(other.gameObject);
            }
        }
</pre>
- save, unity
- H, Player
    - Tag: Player
- back to script
- build the on item pickup logic
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private void OnItemPickup(GameObject player)
        {
            switch (type)
            {
                case ItemType.BlastRadius: 
                    player.GetComponent&lt;BombController&gt;().IncrementBlastRadius(1);
                    break;
                case ItemType.ExtraBomb:
                    player.GetComponent&lt;BombController&gt;().IncrementBombs(1);
                    break;
                case ItemType.SpeedIncrease:
                    player.GetComponent&lt;MovementController&gt;().IncrementSpeed(1f);
                    break;
                default:
                    break;
            }

            Destroy(gameObject);
        }
</pre>
- observe I went off script. I prefer accessors.
- also, I want the behavior controlled at the controller.
- will need accessors
- add accessors to BombController
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        public void IncrementBombs(int bombs)
        {
            this.bombAmount += bombs;
            this.bombsRemaining += bombs;
        }
        public void IncrementBlastRadius(int radius)
        {
            this.explosionRadius += radius;
        }
</pre>
- add accessots to MovementController
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        public void IncrementSpeed(float speed)
        {
            this.speed += speed;
        }
</pre>
- some folks will ask about the inefficients of calling GetComponet multiple times
- there can be four different players
- the alternative is switching
- a better approach is to add a Player script, casting, and calling that
- but that is too off script; add as a nice to have
- next we need to spawn items (maybe) when bricks are destroyed.
- open Destructible script
- add spawnables
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        [Range(0.0f,1.0f)]
        [SerializeField] private float spawnChance = .2f;

        [SerializeField] private GameObject[] spawnableItems;

</pre>
- unity, assign stuff to prefab Destructible
- back to script
- on destroy, random chance to create pickup item
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private void OnDestroy()
        {
            if (spawnableItems == null || 
                spawnableItems.Length == 0 || 
                Random.value > spawnChance) return;

            int index = Random.Range(0, spawnableItems.Length);
            Instantiate(spawnableItems[index], transform.position, Quaternion.identity);
        }
</pre>
- again I prefer abort logic. Personal preference.
- also, I am not happy about  instantiating things in a Destroy
- it can lead to race conditions, and is bad practice
- add a nice to have to create a DropAndDie method
- save, unity, test
- hehe. starting to feel like a game :)
- oh, and I did set the Player tag, so I don't have the author's problem
- <img src="057-Unity_GamePlay_ver1.gif" width="500">

# Death
https://youtu.be/8agb6x5RpOI?t=7392
- in MovementController
- we want on trigger (like if you hit the flame)
- add SF
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        [SerializeField] private AnimatedSpriteRenderer spriteRendererDeath;
</pre>
- and some code to hande disable and death
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.layer == Layers.Explosion)
            {
                StartCoroutine(DeathSequence());
            }

        }
        private IEnumerator DeathSequence()
        {
            enabled = false;
            GetComponent<BombController>().enabled = false;
            spriteRendererUp.enabled = false;
            spriteRendererDown.enabled = false;
            spriteRendererLeft.enabled = false;
            spriteRendererRight.enabled = false;

            spriteRendererDeath.enabled = true;

            yield return new WaitForSecondsRealtime(1.25f);
            gameObject.SetActive(false);

        }
</pre>
- I use a coroutine, but same idea as author.
- save, unity
- we need to create the death animation
- dupe H, Player, Right; rename Death
    - PlayerWhiteDeath_0 (_1, 2,,, etc)
    - Loop [ ]
    - Idle [ ]
- H, Player; drag in Death 
- my A, Prefabs, Explosion
    - Layer: Explosion (mine is already this)
- author is adding a bunch of Layers, which I did earlier
- H, Player
    - Layer: Player
- A, Prefabs ItemPickup*
    - Layer: Item
- A, Prefabs Explosion
    - Layer: Explosion
- A, Prefabs Destructible
    - Layer: Stage
- A, Prefabs Destructible
    - Layer: Bomb
- test
- oops, I forgot
- A, Prefabs, Explosion
    - Is Trigger [x]

# Second Player

- dupe H, Player; name Player2
    - Position: 6, -5 , 0
## Assign sprites
- H, Player2, Up
    - Sprite: PlayerBlackWalk_0
    - Animation Sprites:
        - PlayerBlackWalk_0
        - PlayerBlackWalk_1
        - PlayerBlackWalk_2
        - PlayerBlackWalk_3
    - Idle Sprite: PlayerBlackWalk_0
- H, Player2, Down
    - Sprite: PlayerBlackWalk_4
    - Animation Sprites:
        - PlayerBlackWalk_4
        - PlayerBlackWalk_5
        - PlayerBlackWalk_6
        - PlayerBlackWalk_7
    - Idle Sprite: PlayerBlackWalk_4
- H, Player2, Left
    - Sprite: PlayerBlackWalk_8
    - Animation Sprites:
        - PlayerBlackWalk_8
        - PlayerBlackWalk_9
        - PlayerBlackWalk_10
        - PlayerBlackWalk_11
    - Idle Sprite: PlayerBlackWalk_8
- H, Player2, Right
    - Sprite: PlayerBlackWalk_12
    - Animation Sprites:
        - PlayerBlackWalk_12
        - PlayerBlackWalk_13
        - PlayerBlackWalk_14
        - PlayerBlackWalk_15
    - Idle Sprite: PlayerBlackWalk_12
- H, Player2, Death
    - Sprite: PlayerBlackDeath_0
    - Animation Sprites:
        - PlayerBlackDeath_0
        - PlayerBlackDeath_1
        - PlayerBlackDeath_2
        - PlayerBlackDeath_3
        - PlayerBlackDeath_4
        - PlayerBlackDeath_5
    - Idle Sprite: PlayerBlackDeath_0
## Assign controls
- H, Player2
    - Input Up: Up Arrow
    - Input Down: Down Arrow
    - Input Left: Left Arrow
    - Input Right: Right Arrow
    - Bomb: Input Key: Right Shift
## Notes
- You can do this for blue and red players if desired
- Play is local only, though you could have more than one keyboard

# Win
https://youtu.be/8agb6x5RpOI?t=8079
- A, Scripts; create Mono, name GameManager
- I expect the author has his own ideas for this, but I have a pattern I use
- now, the pattern has changed as of 6.6/6.7
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace BomberMan
{
    [AutoStaticsCleanup]
    public partial class GameManager : MonoBehaviour
    {
        private static GameManager instance;
        public static GameManager Instance { get => instance; private set => instance = value; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

    }
}
</pre>
- ok, now we can code
- add in SF
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        [SerializeField] private GameObject[] players;
</pre>
- add in a check win state method
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
using System.Collections;
...
        public void CheckWinState()
        {
            int aliveCount = 0;

            foreach (GameObject player in players)
            {
                if (player.activeSelf == true)
                {
                    aliveCount++;
                }

            }
            if (aliveCount <=1)
            {
                StartCoroutine(NewGame());
            }

        }
        private IEnumerator NewGame()
        {
            yield return new WaitForSecondsRealtime(3.0f);
            Debug.Log("----==== NewGame ====----");
        }
...
</pre>
- next, need call when player dies
- in MovementController
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private IEnumerator DeathSequence()
        {
...

            yield return new WaitForSecondsRealtime(1.25f);
            gameObject.SetActive(false);
            GameManager.Instance.CheckWinState(); // <--- HERE

        }
</pre>
- save, unity
- H, GameManager
    - add comp: GameManager
        - add Player
        - add Player2
- test, kill a player, observe the log message


# New Game
- for now, lets just load
- File-Build Profiles
- Scene List
- [x] Scenes/BomberMan  0
- so, if we had a lot of scenes, I would make a class
- open GameManager script
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
using UnityEngine.SceneManagement;
</pre>
- add a New Game script
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private IEnumerator NewGame()
        {
            yield return new WaitForSecondsRealtime(3.0f);
            // reset score, etc here
            LoadLevel(0);
        }
        private async void LoadLevel(int index)
        {
            //level = index;
            Camera camera = Camera.main;
            if (camera != null) // note: this will happen, in Preload
            {
                camera.cullingMask = 0;
            }
            await Awaitable.WaitForSecondsAsync(1f, destroyCancellationToken);
            SceneManager.LoadScene(index);

        }
</pre>
- found a little bug
- if you use two bombs, you will get a second attempt to check a players
- status
- so, add a null check
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        public void CheckWinState()
        {
            int aliveCount = 0;

            foreach (GameObject player in players)
            {
                if (player != null && player.activeSelf == true)   // <--- HERE
                {
                    aliveCount++;
                }

            }
...
</pre>
- so now the screen blackens, and next round starts.

# Bugs/Todo/Nice To Haves
- sound effects
- background music
- score
- UI (to display stats)
- animationFrame should not increment if we are not looping
- add a Player script, casting, and calling that for pickups
- pickups should call DropAndDie and not OnDestroy
- are the buffs from pickups permanent? (for the round)
- (rounds end on timeout, rounds end when last man standing, or none)
