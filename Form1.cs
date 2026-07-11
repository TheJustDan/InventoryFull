using System;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;
using System.Collections.Generic;
using System.IO;

namespace InventoryFull
{
    public enum InventoryState
    {
        SelectingItem,
        SelectingAction,
        ShowingInfo
    }
    public partial class Form1 : Form

    {
        Player player = new Player();
        Bitmap spriteSheet;
        Bitmap spriteSheet2;
        Bitmap inventoryBox;
        Bitmap heartTexture;
        System.Windows.Forms.Timer gameTimer = new System.Windows.Forms.Timer();
        HashSet<Keys> pressedKeys = new HashSet<Keys>();
        int animationCounter = 0;

        List<Item> itemsInWorld = new List<Item>();
        List<Item> inventory = new List<Item>();

        bool isMenuOpen = false;
        int selectedMenuIndex = 0;
        int selectedItemIndex = 0;
        bool isInSubMenu = false;

        public enum InventoryState { SelectingItem, SelectingAction, ShowingInfo }
        InventoryState currentInvState = InventoryState.SelectingItem;
        int selectedActionIndex = 0;

        public static string EquippedWeapon { get; set; } = "None";
        public static string EquippedArmor { get; set; } = "None";
        public static int CurrentHP { get; set; } = 10;
        public static int MaxHP { get; set; } = 20;

        PrivateFontCollection fontCollection = new PrivateFontCollection();
        Font pixelFont;
        Font pixelFontSmall;

        bool isChatOpen = false;
        string chatInputText = "";
        List<ChatMessage> chatHistory = new List<ChatMessage>();

        private SolidBrush chatBgBrush = new SolidBrush(Color.FromArgb(180, 15, 15, 15));
        private SolidBrush historyBgBrush = new SolidBrush(Color.FromArgb(120, 0, 0, 0));

        private dynamic audioPlayer;
        private string clickSoundPath;
        private dynamic musicPlayer;
        private string musicSoundPath;

        Bitmap dialogBoxTexture;

        private string phoneRingSoundPath;
        private string endOfCallSoundPath;

        bool isCalling = false;
        int callState = 0;
        int callTickCounter = 0;
        string fullTextToType = ""; 
        string currentTypedText = "";
        int textCharIndex = 0;
        int textTypeDelay = 0;

        bool useSecondSkin = false;

        bool isFullScreen = false;
        Size originalWindowSize = new Size(800, 600);
        const float GameAspectRatio = 4.0f / 3.0f;
        Bitmap gameBuffer;
        Graphics gameGraphics;

        public struct Snowflake
        {
            public float X { get; set; }
            public float Y { get; set; }
            public float VSpeed { get; set; }
            public float HSpeed { get; set; }
            public float Scale { get; set; }
            public float Alpha { get; set; }
            public bool IsActive { get; set; }
        }

        private Snowflake[] snowflakes = new Snowflake[60];
        private Bitmap snowTexture;
        private bool isSnowEnabled = false;

        private Snowflake[] raindrops = new Snowflake[120];
        private Bitmap rainTexture;
        private bool isRainEnabled = false;
        private string rainSoundPath;
        private dynamic rainPlayer;

        Random rand = new Random();
        bool isSecretCall = false;

        private List<string> secretPhoneCalls = new List<string>
        {
            "Stop calling me all the time!!!!!",
            "I love pancakes; pancakes are awesome.",
            "Do you like playing games? I absolutely love them!!!",
            "I have a cat named Nessie! She's the best!!!",
            "I hate sleeping on a schedule. It sucks.",
            "I'm craving some candy... But there isn't any.",
            "It's time for me to go to bed, but I don't want to—and I do want to.",
            "Going to college is a drag.",
            "A carefree childhood is the best time of life.",
            "One skeleton doesn't like putting away socks.",
            "How many times have you called already?",
            "I hate it when people are CONSTANTLY CALLING ME.",
            "I love cocoa. Who doesn't love it?",
            "Coffee with Oreos—it's like a fairy tale...",
            "I want to be a baby again.",
            "Things used to be better.",
            "Michael Jackson is the best artist.",
            "I'm really tired; let me get some sleep.",
            "Break that phone and throw it away!!!!",
            "This game was made on a shoestring budget, right?",
            "Give me some free money.",
            "I hope you're not tired of hanging around here forever."
        };


        private List<int> availableSecretIndices = new List<int>();

        public struct ChatMessage
        {
            public string Text { get; set; }
            public int TickAge { get; set; }

            public ChatMessage(string text)
            {
                Text = text;
                TickAge = 0;
            }
        }

        public Form1()
        {

            this.Text = "InventoryFull";
            this.ClientSize = originalWindowSize;
            this.StartPosition = FormStartPosition.CenterScreen;

            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint, true);
            this.UpdateStyles();

            gameBuffer = new Bitmap(800, 600);
            gameGraphics = Graphics.FromImage(gameBuffer);

            string texturesPath = Path.Combine(Application.StartupPath, "textures");
            string fontPath = Path.Combine(texturesPath, "pixel.ttf");

            if (File.Exists(fontPath))
            {
                fontCollection.AddFontFile(fontPath);
                pixelFont = new Font(fontCollection.Families[0], 18, FontStyle.Regular);
                pixelFontSmall = new Font(fontCollection.Families[0], 14, FontStyle.Regular);
            }
            else
            {
                pixelFont = new Font("Courier New", 18, FontStyle.Bold);
                pixelFontSmall = new Font("Courier New", 14, FontStyle.Bold);
            }

            string playerPath = Path.Combine(texturesPath, "player.bmp");
            if (File.Exists(playerPath))
            {
                spriteSheet = new Bitmap(playerPath);
                spriteSheet.MakeTransparent(Color.White);
            }

            string player2Path = Path.Combine(texturesPath, "player_2.bmp");
            if (File.Exists(player2Path))
            {
                spriteSheet2 = new Bitmap(player2Path);
                spriteSheet2.MakeTransparent(Color.White);
            }

            string invPath = Path.Combine(texturesPath, "inventory.bmp");
            if (File.Exists(invPath))
            {
                inventoryBox = new Bitmap(invPath);
                inventoryBox.MakeTransparent(Color.White);
            }

            string heartPath = Path.Combine(texturesPath, "heart.bmp");
            if (File.Exists(heartPath))
            {
                heartTexture = new Bitmap(heartPath);
                heartTexture.MakeTransparent(Color.White);
            }

            try
            {
                Type playerType = Type.GetTypeFromProgID("WMPlayer.OCX.7");
                if (playerType != null)
                {
                    audioPlayer = Activator.CreateInstance(playerType);
                    audioPlayer.settings.volume = 100;

                    musicPlayer = Activator.CreateInstance(playerType);
                    musicPlayer.settings.volume = 50;
                    musicPlayer.settings.setMode("loop", true);

                    rainPlayer = Activator.CreateInstance(playerType);
                    rainPlayer.settings.volume = 40; 
                    rainPlayer.settings.setMode("loop", true);
                }

                for (int i = 0; i < secretPhoneCalls.Count; i++)
                {
                    availableSecretIndices.Add(i);
                }
            }
            catch { }

            LoadItems();

            gameTimer.Interval = 16;
            gameTimer.Tick += UpdateGame;
            gameTimer.Start();

            this.KeyDown += Form1_KeyDown;
            this.KeyPress += (s, e) => {
                if (isChatOpen)
                {
                    if (e.KeyChar == (char)Keys.Back)
                    {
                        if (chatInputText.Length > 0)
                        {
                            chatInputText = chatInputText.Substring(0, chatInputText.Length - 1);
                        }
                    }
                    else if (!char.IsControl(e.KeyChar))
                    {
                        if (chatInputText.Length < 30)
                        {
                            chatInputText += e.KeyChar;
                        }
                    }
                    this.Invalidate();
                }
            };
            this.KeyUp += (s, e) => pressedKeys.Remove(e.KeyCode);

            this.FormClosing += (s, e) => {
                if (gameGraphics != null) gameGraphics.Dispose();
                if (gameBuffer != null) gameBuffer.Dispose();
            };
        }

        private void LoadItems()
        {
            string texturesPath = Path.Combine(Application.StartupPath, "textures");

            string knifePath = Path.Combine(texturesPath, "broken_knife.bmp");
            if (File.Exists(knifePath))
            {
                Bitmap knifeBit = new Bitmap(knifePath);
                knifeBit.MakeTransparent(Color.White);
                itemsInWorld.Add(new Knife(400, 300, knifeBit));
            }

            string bandagePath = Path.Combine(texturesPath, "bandage.bmp");
            if (File.Exists(bandagePath))
            {
                Bitmap bandageBit = new Bitmap(bandagePath);
                bandageBit.MakeTransparent(Color.White);
                itemsInWorld.Add(new Bandage(600, 200, bandageBit));
            }

            string chocolatePath = Path.Combine(texturesPath, "chocolate.bmp");
            if (File.Exists(chocolatePath))
            {
                Bitmap chocolateBit = new Bitmap(chocolatePath);
                chocolateBit.MakeTransparent(Color.White);

                itemsInWorld.Add(new Chocolate(200, 400, chocolateBit));
                itemsInWorld.Add(new Chocolate(150, 150, chocolateBit));
                itemsInWorld.Add(new Chocolate(500, 120, chocolateBit));
                itemsInWorld.Add(new Chocolate(100, 500, chocolateBit));
                itemsInWorld.Add(new Chocolate(650, 450, chocolateBit));
                itemsInWorld.Add(new Chocolate(350, 220, chocolateBit));
            }

            string dialogPath = Path.Combine(texturesPath, "dialog_box.bmp");
            if (File.Exists(dialogPath))
            {
                dialogBoxTexture = new Bitmap(dialogPath);
                dialogBoxTexture.MakeTransparent(Color.White);
            }

            string snowPath = Path.Combine(texturesPath, "snow.bmp");
            if (File.Exists(snowPath))
            {
                snowTexture = new Bitmap(snowPath);
                snowTexture.MakeTransparent(Color.White);
            }

            string rainPath = Path.Combine(texturesPath, "rain.bmp");
            if (File.Exists(rainPath))
            {
                rainTexture = new Bitmap(rainPath);
                rainTexture.MakeTransparent(Color.White);
            }

            string projectRoot = Path.GetDirectoryName(texturesPath);
            clickSoundPath = Path.Combine(projectRoot, "sounds", "click.mp3");
            musicSoundPath = Path.Combine(projectRoot, "sounds", "rumble.mp3");
            rainSoundPath = Path.Combine(projectRoot, "sounds", "rain.mp3");
            phoneRingSoundPath = Path.Combine(Application.StartupPath, "sounds", "phone_ring.mp3");
            endOfCallSoundPath = Path.Combine(Application.StartupPath, "sounds", "end_of_call.mp3");

            if (musicPlayer != null && File.Exists(musicSoundPath))
            {
                musicPlayer.URL = musicSoundPath;
                musicPlayer.controls.play();
            }

            for (int i = 0; i < snowflakes.Length; i++)
            {
                snowflakes[i] = new Snowflake { IsActive = false };
            }

            for (int i = 0; i < raindrops.Length; i++)
            {
                raindrops[i] = new Snowflake { IsActive = false };
            }
        }

        private void PlayClick()
        {
            try
            {
                if (!string.IsNullOrEmpty(clickSoundPath) && File.Exists(clickSoundPath))
                {
                    Type playerType = Type.GetTypeFromProgID("WMPlayer.OCX.7");
                    if (playerType != null)
                    {
                        dynamic temporaryClickPlayer = Activator.CreateInstance(playerType);
                        temporaryClickPlayer.settings.volume = 75;
                        temporaryClickPlayer.URL = clickSoundPath;
                        temporaryClickPlayer.controls.play();
                    }
                }
            }
            catch
            {
            }
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            pressedKeys.Add(e.KeyCode);

            if (isCalling)
            {
                return;
            }

            if (e.KeyCode == Keys.G)
            {
                if (spriteSheet2 != null)
                {
                    useSecondSkin = !useSecondSkin;
                    this.Invalidate();
                }
                return;
            }

            if (e.KeyCode == Keys.Y)
            {
                isSnowEnabled = !isSnowEnabled;
                PlayClick();
                this.Invalidate();
                return;
            }

            if (e.KeyCode == Keys.U)
            {
                isRainEnabled = !isRainEnabled;
                PlayClick();

                if (rainPlayer != null)
                {
                    if (isRainEnabled)
                        rainPlayer.controls.play();
                    else
                        rainPlayer.controls.stop();
                }

                this.Invalidate();
                return;
            }

            if (e.KeyCode == Keys.F4)
            {
                isFullScreen = !isFullScreen;

                if (isFullScreen)
                {
                    this.FormBorderStyle = FormBorderStyle.None;
                    this.WindowState = FormWindowState.Maximized;
                }
                else
                {
                    this.FormBorderStyle = FormBorderStyle.Sizable;
                    this.WindowState = FormWindowState.Normal;
                    this.Size = originalWindowSize;
                }
                this.Invalidate();
                return;
            }

            if (isChatOpen)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (!string.IsNullOrWhiteSpace(chatInputText))
                    {
                        chatHistory.Add(new ChatMessage(chatInputText));
                    }

                    chatInputText = "";
                    isChatOpen = false;
                    pressedKeys.Clear();
                    PlayClick();
                    this.Invalidate();
                    return;
                }
                if (e.KeyCode == Keys.Escape)
                {
                    chatInputText = "";
                    isChatOpen = false;
                    pressedKeys.Clear();
                    PlayClick();
                    this.Invalidate();
                    return;
                }

                return;
            }
            else
            {
                if (e.KeyCode == Keys.T && !isMenuOpen)
                {
                    isChatOpen = true;
                    chatInputText = "";
                    pressedKeys.Clear();
                    PlayClick();
                    this.Invalidate();
                    return;
                }
            }

            if (e.KeyCode == Keys.C)
            {
                isMenuOpen = !isMenuOpen;
                isInSubMenu = false;
                currentInvState = InventoryState.SelectingItem;
                pressedKeys.Clear();
                
                PlayClick();
               
                this.Invalidate();
                return;
            }

            if (isMenuOpen)
            {
                if (!isInSubMenu)
                {
                    if (e.KeyCode == Keys.S)
                    {
                        selectedMenuIndex = (selectedMenuIndex + 1) % 3;
                        PlayClick();
                    }
                    if (e.KeyCode == Keys.W)
                    {
                        selectedMenuIndex = (selectedMenuIndex - 1 + 3) % 3;
                        PlayClick();
                    }
                    if (e.KeyCode == Keys.Z)
                    {
                        if ((selectedMenuIndex == 0 && inventory.Count > 0) || selectedMenuIndex == 1 || selectedMenuIndex == 2)
                        {
                            isInSubMenu = true;
                            selectedItemIndex = 0;
                            currentInvState = InventoryState.SelectingItem;
                            PlayClick();
                        }
                    }
                    this.Invalidate();
                    return;
                }
                else
                {
                    if (selectedMenuIndex == 0)
                    {
                        if (currentInvState == InventoryState.SelectingItem)
                        {
                            if (e.KeyCode == Keys.S)
                            {
                                selectedItemIndex = (selectedItemIndex + 1) % inventory.Count;
                                PlayClick();
                            }
                            if (e.KeyCode == Keys.W)
                            {
                                selectedItemIndex = (selectedItemIndex - 1 + inventory.Count) % inventory.Count;
                                PlayClick();
                            }
                            if (e.KeyCode == Keys.X)
                            {
                                isInSubMenu = false;
                                PlayClick();
                            }
                            if (e.KeyCode == Keys.Z && inventory.Count > 0)
                            {
                                currentInvState = InventoryState.SelectingAction;
                                selectedActionIndex = 0;
                                PlayClick();
                            }
                        }
                        else if (currentInvState == InventoryState.SelectingAction)
                        {
                            if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right)
                            {
                                selectedActionIndex = (selectedActionIndex + 1) % 3;
                                PlayClick();
                            }
                            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left)
                            {
                                selectedActionIndex = (selectedActionIndex - 1 + 3) % 3;
                                PlayClick();
                            }
                            if (e.KeyCode == Keys.X)
                            {
                                currentInvState = InventoryState.SelectingItem;
                                PlayClick();
                            }
                            if (e.KeyCode == Keys.Z)
                            {
                                PlayClick();
                                var selectedItem = inventory[selectedItemIndex];

                                if (selectedActionIndex == 0)
                                {
                                    if (selectedItem.Name.ToLower() == "broken_knife" || selectedItem.Name.ToLower() == "broken knife")
                                    {
                                        EquippedWeapon = "Broken Knife";
                                    }
                                    else if (selectedItem.Name.ToLower() == "bandage")
                                    {
                                        EquippedArmor = "Bandage";
                                        CurrentHP = Math.Min(MaxHP, CurrentHP + 10);
                                    }
                                    else
                                    {
                                        selectedItem.Use();
                                    }

                                    inventory.RemoveAt(selectedItemIndex);
                                    selectedItemIndex = 0;
                                    currentInvState = InventoryState.SelectingItem;
                                    if (inventory.Count == 0) isInSubMenu = false;
                                }
                                else if (selectedActionIndex == 1)
                                {
                                    currentInvState = InventoryState.ShowingInfo;

                                    fullTextToType = selectedItem.Description;
                                    currentTypedText = "";
                                    textCharIndex = 0;
                                    textTypeDelay = 0;
                                }
                                else if (selectedActionIndex == 2)
                                {
                                    selectedItem.X = player.X + 20;
                                    selectedItem.Y = player.Y + 60;
                                    selectedItem.IsOnGround = true;
                                    itemsInWorld.Add(selectedItem);

                                    inventory.RemoveAt(selectedItemIndex);
                                    selectedItemIndex = 0;
                                    currentInvState = InventoryState.SelectingItem;
                                    if (inventory.Count == 0) isInSubMenu = false;
                                }
                            }
                        }
                        else if (currentInvState == InventoryState.ShowingInfo)
                        {
                            if (e.KeyCode == Keys.X || e.KeyCode == Keys.Z)
                            {
                                currentInvState = InventoryState.SelectingAction;
                                PlayClick();
                            }
                        }
                        this.Invalidate();
                        return;
                    }

                    else if (selectedMenuIndex == 1)
                    {
                        if (e.KeyCode == Keys.X)
                        {
                            isInSubMenu = false;
                            PlayClick();
                        }
                        this.Invalidate();
                        return;
                    }

                    else if (selectedMenuIndex == 2)
                    {
                        if (e.KeyCode == Keys.X)
                        {
                            isInSubMenu = false;
                            PlayClick();
                        }
                        if (e.KeyCode == Keys.Z)
                        {
                            if (selectedItemIndex == 0 && !isCalling)
                            {
                                isCalling = true;
                                callState = 1;
                                callTickCounter = 0;
                                isMenuOpen = false;
                                isInSubMenu = false;
                                pressedKeys.Clear();

                                if (rand.Next(100) < 13 && availableSecretIndices.Count > 0);
                                else isSecretCall = false;

                                fullTextToType = "Call...";
                                currentTypedText = "";
                                textCharIndex = 0;
                                textTypeDelay = 0;

                                if (audioPlayer != null && File.Exists(phoneRingSoundPath))
                                {
                                    audioPlayer.URL = phoneRingSoundPath;
                                    audioPlayer.controls.play();
                                }
                            }
                        }
                        this.Invalidate();
                        return;
                    }
                }
            }
        }

        private void UpdateGame(object? sender, EventArgs e)
        {
            for (int i = chatHistory.Count - 1; i >= 0; i--)
            {
                var msg = chatHistory[i];
                msg.TickAge++;
                chatHistory[i] = msg;
                if (msg.TickAge >= 1920)
                {
                    chatHistory.RemoveAt(i);
                }
            }

            float camX = player.X - 400;
            float camY = player.Y - 300;

            if (isSnowEnabled)
            {
                for (int i = 0; i < snowflakes.Length; i++)
                {
                    if (snowflakes[i].IsActive)
                    {
                        snowflakes[i].Y += snowflakes[i].VSpeed;
                        snowflakes[i].X += snowflakes[i].HSpeed;

                        float swayAmplitude = (2.0f - snowflakes[i].Scale) * 0.3f;
                        snowflakes[i].X += (float)Math.Sin(snowflakes[i].Y / 40.0f) * swayAmplitude;

                        if (snowflakes[i].Y > camY + 700 || snowflakes[i].X < camX - 300 || snowflakes[i].X > camX + 1100)
                        {
                            snowflakes[i].IsActive = false;
                        }
                    }
                    else if (rand.Next(10) == 1)
                    {
                        float spawnX;
                        float spawnY;

                        if (rand.Next(3) == 1)
                        {
                            spawnX = rand.Next((int)camX - 200, (int)camX + 1000);
                            spawnY = rand.Next((int)camY - 50, (int)camY + 600);
                        }
                        else
                        {
                            spawnX = rand.Next((int)camX - 300, (int)camX + 1100);
                            spawnY = camY - 50;
                        }

                        float scale = (float)(0.4f + rand.NextDouble() * 1.1f);

                        float baseVSpeed = scale * 2.0f + (float)(0.4f + rand.NextDouble() * 0.6f);

                        float baseHSpeed = -1.0f - (1.5f - scale) * 0.5f;

                        snowflakes[i].X = spawnX;
                        snowflakes[i].Y = spawnY;
                        snowflakes[i].VSpeed = baseVSpeed;
                        snowflakes[i].HSpeed = baseHSpeed;
                        snowflakes[i].Scale = scale;

                        snowflakes[i].Alpha = (float)(0.3f + (scale * 0.4f));

                        snowflakes[i].IsActive = true;
                    }
                }
            }
            else
            {
                for (int i = 0; i < snowflakes.Length; i++) snowflakes[i].IsActive = false;
            }

            if (isRainEnabled)
            {
                for (int i = 0; i < raindrops.Length; i++)
                {
                    if (raindrops[i].IsActive)
                    {
                        raindrops[i].Y += raindrops[i].VSpeed;
                        raindrops[i].X += raindrops[i].HSpeed;

                        if (raindrops[i].Y > camY + 650 || raindrops[i].X < camX - 150 || raindrops[i].X > camX + 950)
                        {
                            raindrops[i].IsActive = false;
                        }
                    }
                    else if (rand.Next(8) == 1)
                    {
                        raindrops[i].X = rand.Next((int)camX - 50, (int)camX + 950);
                        raindrops[i].Y = camY - 40;
                        raindrops[i].VSpeed = (float)(7.0f + rand.NextDouble() * 4.0f);
                        raindrops[i].HSpeed = -2.5f;
                        raindrops[i].Scale = (float)(0.5f + rand.NextDouble() * 0.7f);
                        raindrops[i].Alpha = (float)(0.3f + rand.NextDouble() * 0.4f);
                        raindrops[i].IsActive = true;
                    }
                }
            }
            else
            {
                for (int i = 0; i < raindrops.Length; i++) raindrops[i].IsActive = false;
            }

            if (isCalling || (isMenuOpen && isInSubMenu && selectedMenuIndex == 0 && currentInvState == InventoryState.ShowingInfo))
            {
                if (fullTextToType != null && textCharIndex < fullTextToType.Length)
                {
                    textTypeDelay++;

                    int targetDelay = isCalling ? 3 : 2;

                    if (textTypeDelay >= targetDelay)
                    {
                        currentTypedText += fullTextToType[textCharIndex];
                        textCharIndex++;
                        textTypeDelay = 0;
                    }
                }
            }

            if (isCalling)
            {
                isMenuOpen = false;
                isInSubMenu = false;
                player.IsMoving = false;
                player.UpdateAnimation();

                callTickCounter++;

                if (callState == 1)
                {
                    if (textCharIndex >= fullTextToType.Length)
                    {
                        textTypeDelay++;
                        if (textTypeDelay >= 25)
                        {
                            currentTypedText = "";
                            textCharIndex = 0;
                            textTypeDelay = 0;

                            if (audioPlayer != null && File.Exists(phoneRingSoundPath))
                            {
                                audioPlayer.controls.stop();
                                audioPlayer.controls.play();
                            }
                        }
                    }

                    if (callTickCounter > 240)
                    {
                        callState = 2;
                        callTickCounter = 0;

                        if (audioPlayer != null)
                        {
                            audioPlayer.controls.stop();
                        }

                        if (isSecretCall)
                        {
                            int randomListIndex = rand.Next(availableSecretIndices.Count);
                            int actualPhraseIndex = availableSecretIndices[randomListIndex];

                            fullTextToType = secretPhoneCalls[actualPhraseIndex];

                            availableSecretIndices.RemoveAt(randomListIndex);
                        }
                        else
                        {
                            if (audioPlayer != null && File.Exists(endOfCallSoundPath))
                            {
                                audioPlayer.URL = endOfCallSoundPath;
                                audioPlayer.controls.play();
                            }
                            fullTextToType = "You were unable to get through.";
                        }

                        currentTypedText = "";
                        textCharIndex = 0;
                        textTypeDelay = 0;

                        this.Invalidate();
                        return;
                    }
                }
                else if (callState == 2)
                {
                    int displayTime = isSecretCall ? 320 : 180;

                    if (callTickCounter > displayTime)
                    {
                        if (isSecretCall && audioPlayer != null && File.Exists(endOfCallSoundPath))
                        {
                            audioPlayer.URL = endOfCallSoundPath;
                            audioPlayer.controls.play();
                        }
                        else
                        {
                            if (audioPlayer != null) audioPlayer.controls.stop();
                        }

                        isCalling = false;
                        callState = 0;
                        callTickCounter = 0;
                        isSecretCall = false;
                    }
                }

                this.Invalidate();
                return;
            }

            if (isMenuOpen || isChatOpen)
            {
                player.IsMoving = false;
                player.UpdateAnimation();
                this.Invalidate();
                return;
            }

            player.IsMoving = false;
            bool isOverloaded = (inventory.Count >= 8);

            if (!isOverloaded)
            {
                if (pressedKeys.Contains(Keys.W)) { player.Y -= player.Speed; player.Direction = 3; player.IsMoving = true; }
                if (pressedKeys.Contains(Keys.S)) { player.Y += player.Speed; player.Direction = 0; player.IsMoving = true; }
                if (pressedKeys.Contains(Keys.A)) { player.X -= player.Speed; player.Direction = 2; player.IsMoving = true; }
                if (pressedKeys.Contains(Keys.D)) { player.X += player.Speed; player.Direction = 1; player.IsMoving = true; }
            }

            if (player.IsMoving)
            {
                animationCounter++;
                if (animationCounter % 6 == 0) player.UpdateAnimation();
            }
            else player.UpdateAnimation();

            RectangleF playerHitbox = new RectangleF(player.X + 20, player.Y + 80, 50, 40);
            for (int i = itemsInWorld.Count - 1; i >= 0; i--)
            {
                if (itemsInWorld[i].IsOnGround && playerHitbox.IntersectsWith(itemsInWorld[i].Hitbox))
                {
                    Item pickedItem = itemsInWorld[i];
                    pickedItem.IsOnGround = false;
                    inventory.Add(pickedItem);
                    itemsInWorld.RemoveAt(i);
                }
            }

            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            gameGraphics.Clear(Color.FromArgb(20, 20, 20));
            gameGraphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            gameGraphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit;

            float cameraX = 405 - player.X - 50;
            float cameraY = 275 - player.Y - 50;

            var originalState = gameGraphics.Save();
            gameGraphics.TranslateTransform(cameraX, cameraY);

            foreach (var item in itemsInWorld) item.Draw(gameGraphics);

            if (useSecondSkin) player.Draw(gameGraphics, spriteSheet2);
            else player.Draw(gameGraphics, spriteSheet);

            gameGraphics.Restore(originalState);

            if (isSnowEnabled)
            {
                float camX = player.X - 400;
                float camY = player.Y - 300;

                foreach (var snow in snowflakes)
                {
                    if (!snow.IsActive) continue;
                    int baseSize = 16;
                    int drawSize = (int)(baseSize * snow.Scale);

                    float screenX = snow.X - camX;
                    float screenY = snow.Y - camY;

                    if (snowTexture != null)
                    {
                        System.Drawing.Imaging.ColorMatrix matrix = new System.Drawing.Imaging.ColorMatrix();
                        matrix.Matrix33 = snow.Alpha;

                        using (System.Drawing.Imaging.ImageAttributes attributes = new System.Drawing.Imaging.ImageAttributes())
                        {
                            attributes.SetColorMatrix(matrix, System.Drawing.Imaging.ColorMatrixFlag.Default, System.Drawing.Imaging.ColorAdjustType.Bitmap);

                            gameGraphics.DrawImage(
                                snowTexture,
                                new Rectangle((int)screenX, (int)screenY, drawSize, drawSize),
                                0, 0, snowTexture.Width, snowTexture.Height,
                                GraphicsUnit.Pixel,
                                attributes
                            );
                        }
                    }
                    else
                    {
                        int alphaByte = (int)(snow.Alpha * 255);
                        using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(alphaByte, 255, 255, 255)))
                        {
                            gameGraphics.FillRectangle(textBrush, screenX, screenY, drawSize / 2, drawSize / 2);
                        }
                    }
                }
            }

            if (isRainEnabled)
            {
                float camX = player.X - 400;
                float camY = player.Y - 300;

                foreach (var rain in raindrops)
                {
                    if (!rain.IsActive) continue;
                    int baseWidth = 8;
                    int baseHeight = 32;

                    int drawWidth = (int)(baseWidth * rain.Scale);
                    int drawHeight = (int)(baseHeight * rain.Scale);

                    float screenX = rain.X - camX;
                    float screenY = rain.Y - camY;

                    if (rainTexture != null)
                    {
                        System.Drawing.Imaging.ColorMatrix matrix = new System.Drawing.Imaging.ColorMatrix();
                        matrix.Matrix33 = rain.Alpha;

                        using (System.Drawing.Imaging.ImageAttributes attributes = new System.Drawing.Imaging.ImageAttributes())
                        {
                            attributes.SetColorMatrix(matrix, System.Drawing.Imaging.ColorMatrixFlag.Default, System.Drawing.Imaging.ColorAdjustType.Bitmap);

                            gameGraphics.DrawImage(
                                rainTexture,
                                new Rectangle((int)screenX, (int)screenY, drawWidth, drawHeight),
                                0, 0, rainTexture.Width, rainTexture.Height,
                                GraphicsUnit.Pixel,
                                attributes
                            );
                        }
                    }
                    else
                    {
                        int alphaByte = (int)(rain.Alpha * 255);
                        using (SolidBrush rainBrush = new SolidBrush(Color.FromArgb(alphaByte, 100, 150, 255)))
                        {
                            gameGraphics.FillRectangle(rainBrush, screenX, screenY, drawWidth, drawHeight);
                        }
                    }
                }
            }

            if (isCalling)
            {
                int boxX = 50; int boxY = 380; int boxWidth = 700; int boxHeight = 165;
                gameGraphics.FillRectangle(Brushes.Black, boxX, boxY, boxWidth, boxHeight);

                if (dialogBoxTexture != null) gameGraphics.DrawImage(dialogBoxTexture, boxX, boxY, boxWidth, boxHeight);
                else gameGraphics.DrawRectangle(Pens.White, boxX, boxY, boxWidth, boxHeight);

                if (!string.IsNullOrEmpty(currentTypedText))
                {
                    RectangleF textBounds = new RectangleF(boxX + 30, boxY + 30, boxWidth - 60, boxHeight - 40);
                    gameGraphics.DrawString("* " + currentTypedText, pixelFont, Brushes.White, textBounds);
                }
            }
            else if (isMenuOpen)
            {
                DrawInventory(gameGraphics);
            }

            if (isChatOpen || chatHistory.Count > 0)
            {
                int historyY = 460 - (chatHistory.Count * 25);
                for (int i = 0; i < chatHistory.Count; i++)
                {
                    gameGraphics.FillRectangle(historyBgBrush, 20, historyY + (i * 25), 400, 22);
                    gameGraphics.DrawString(chatHistory[i].Text, pixelFontSmall, Brushes.LightGray, 25, historyY + (i * 25));
                }

                if (isChatOpen)
                {
                    gameGraphics.FillRectangle(chatBgBrush, 20, 480, 550, 42);
                    gameGraphics.DrawString("* " + chatInputText + "_", pixelFontSmall, Brushes.White, 35, 492);
                }
            }
                Graphics gMain = e.Graphics;
            gMain.Clear(Color.Black); 

            gMain.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            gMain.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;

            if (isFullScreen)
            {
                float scaleX = (float)this.ClientSize.Width / 800f;
                float scaleY = (float)this.ClientSize.Height / 600f;
                float scale = Math.Min(scaleX, scaleY);

                int drawWidth = (int)(800f * scale);
                int drawHeight = (int)(600f * scale);

                int drawX = (this.ClientSize.Width - drawWidth) / 2;
                int drawY = (this.ClientSize.Height - drawHeight) / 2;

                gMain.DrawImage(gameBuffer, drawX, drawY, drawWidth, drawHeight);
            }
            else
            {
                gMain.DrawImage(gameBuffer, 0, 0, this.ClientSize.Width, this.ClientSize.Height);
            }
        }

        private void DrawInventory(Graphics g)
        {
            if (inventoryBox != null) g.DrawImage(inventoryBox, 30, 100, 180, 280);
            else g.DrawRectangle(Pens.White, 30, 100, 180, 280);

            g.DrawString(useSecondSkin ? "Character" : "Player", pixelFont, Brushes.White, 50, 120);
            g.DrawString("LV 1", pixelFontSmall, Brushes.White, 50, 155);
            g.DrawString($"HP {CurrentHP}/{MaxHP}", pixelFontSmall, Brushes.White, 50, 185);
            g.DrawLine(Pens.Gray, 50, 215, 180, 215);

            g.DrawString("ITEM", pixelFont, Brushes.White, 80, 230);
            g.DrawString("STAT", pixelFont, Brushes.White, 80, 270);
            g.DrawString("CELL", pixelFont, Brushes.White, 80, 310);

            int subMenuX = 230;
            int subMenuY = 100;
            int textOffsetX = subMenuX + 50;

            if (!isInSubMenu)
            {
                int heartY = 234 + (selectedMenuIndex * 40);
                if (heartTexture != null) g.DrawImage(heartTexture, 52, heartY, heartTexture.Width * 1.5f, heartTexture.Height * 1.5f);
                else g.FillEllipse(Brushes.Red, 55, heartY + 4, 12, 12);
            }

            if (isInSubMenu)
            {
                if (inventoryBox != null) g.DrawImage(inventoryBox, subMenuX, subMenuY, 310, 340);
                else g.DrawRectangle(Pens.White, subMenuX, subMenuY, 310, 340);

                if (selectedMenuIndex == 0)
                {
                    int maxSlots = 8;
                    for (int i = 0; i < maxSlots; i++)
                    {
                        int slotY = 125 + (i * 28);

                        if (i == selectedItemIndex && (currentInvState == InventoryState.SelectingAction || currentInvState == InventoryState.ShowingInfo))
                        {
                            if (i < inventory.Count)
                                g.DrawString(inventory[i].Name, pixelFont, Brushes.Yellow, textOffsetX, slotY);
                        }
                        else
                        {
                            if (i < inventory.Count)
                                g.DrawString(inventory[i].Name, pixelFont, Brushes.White, textOffsetX, slotY);
                            else
                                g.DrawString("---", pixelFont, Brushes.Gray, textOffsetX, slotY);
                        }
                    }

                    if (currentInvState == InventoryState.SelectingItem)
                    {
                        int itemHeartY = 129 + (selectedItemIndex * 28);
                        if (heartTexture != null) g.DrawImage(heartTexture, textOffsetX - 28, itemHeartY, heartTexture.Width * 1.5f, heartTexture.Height * 1.5f);
                        else g.FillEllipse(Brushes.Red, textOffsetX - 25, itemHeartY + 4, 12, 12);
                    }

                    if (currentInvState == InventoryState.SelectingAction)
                    {
                        string[] actions = { "USE", "INFO", "DROP" };

                        int totalWidth = 310;
                        int zoneWidth = totalWidth / 3;

                        for (int i = 0; i < actions.Length; i++)
                        {
                            Brush color = (i == selectedActionIndex) ? Brushes.Yellow : Brushes.White;

                            int zoneCenterX = subMenuX + (i * zoneWidth) + (zoneWidth / 2);
                            int actionY = 395;

                            SizeF textSize = g.MeasureString(actions[i], pixelFont);

                            int actionX = (int)(zoneCenterX - (textSize.Width / 2));

                            if (i == selectedActionIndex)
                            {
                                float heartW = heartTexture != null ? heartTexture.Width * 1.2f : 12;
                                float heartH = heartTexture != null ? heartTexture.Height * 1.2f : 12;

                                int heartX = (int)(zoneCenterX - (heartW / 2));

                                int heartY = (int)(actionY - heartH);

                                if (heartTexture != null)
                                    g.DrawImage(heartTexture, heartX, heartY, heartW, heartH);
                                else
                                    g.FillEllipse(Brushes.Yellow, heartX, heartY, 8, 8);
                            }

                            g.DrawString(actions[i], pixelFont, color, actionX, actionY);
                        }
                    }
                    else if (currentInvState == InventoryState.ShowingInfo)
                    {
                        int dialogX = 30;
                        int dialogY = 460;
                        int dialogWidth = 510;
                        int dialogHeight = 120;
                        if (dialogBoxTexture != null)
                        {
                            g.DrawImage(dialogBoxTexture, dialogX, dialogY, dialogWidth, dialogHeight);
                        }
                        else
                        {
                            g.FillRectangle(Brushes.Black, dialogX, dialogY, dialogWidth, dialogHeight);
                            g.DrawRectangle(Pens.White, dialogX, dialogY, dialogWidth, dialogHeight);
                        }

                        if (selectedItemIndex < inventory.Count)
                        {
                            RectangleF textBounds = new RectangleF(dialogX + 25, dialogY + 20, dialogWidth - 50, dialogHeight - 40);

                            g.DrawString(currentTypedText, pixelFont, Brushes.White, textBounds);
                        }
                    }
                }
                else if (selectedMenuIndex == 1)
                {
                    g.DrawString(useSecondSkin ? "\"Character\"" : "\"Player\"", pixelFont, Brushes.White, subMenuX + 30, 120);
                    g.DrawString("LV  1", pixelFontSmall, Brushes.White, subMenuX + 30, 155);
                    g.DrawString($"HP  {CurrentHP}/{MaxHP}", pixelFontSmall, Brushes.White, subMenuX + 30, 185);
                    g.DrawString("AT  10 (7)", pixelFontSmall, Brushes.White, subMenuX + 30, 225);
                    g.DrawString("DF  10 (5)", pixelFontSmall, Brushes.White, subMenuX + 30, 255);

                    g.DrawString($"WEAPON: {EquippedWeapon}", pixelFontSmall, Brushes.White, subMenuX + 30, 295);
                    g.DrawString($"ARMOR:  {EquippedArmor}", pixelFontSmall, Brushes.White, subMenuX + 30, 325);
                }
                else if (selectedMenuIndex == 2)
                {
                    int contactY = 130;
                    g.DrawString("Unknown", pixelFont, Brushes.White, textOffsetX, contactY);

                    int cellHeartY = 134;
                    if (heartTexture != null)
                    {
                        g.DrawImage(heartTexture, textOffsetX - 28, cellHeartY, heartTexture.Width * 1.5f, heartTexture.Height * 1.5f);
                    }
                    else
                    {
                        g.FillEllipse(Brushes.Red, textOffsetX - 25, cellHeartY + 4, 12, 12);
                    }
                }
            }
        }
    }
}