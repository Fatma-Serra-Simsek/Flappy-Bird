using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace KusOyunu
{
    public partial class FlappyBird : Form
    {
        int gravity = 8;
        int pipeSpeed = 5;
        int score = 0;
        bool isGameOver = false;
        Random random = new Random();

        // Boru dizileri (Designer'daki kontroller)
        PictureBox[] ustBorular;
        PictureBox[] altBorular;

        // Skor ve geri-dönüş yönetimi
        bool[] pipePassed;

        // Başlangıç X konumlarını saklarız (restart için)
        int[] startUstLeft;
        int[] startAltLeft;

        // Desen ve aralık parametreleri
        const int minGap = 110;       // Kuş 40x40 ise 110 güvenlidir
        const int maxGap = 140;       // Çok açılmasın
        int[] pairGapSize;            // Üst için en yakın alt ile kullanılacak boşluk (dinamik)

        int bottomSpacing;            // Alt borular arası yatay mesafe (px)
        int topSpacing;               // Üst borular arası yatay mesafe (px) = bottomSpacing
        int bottomStartLeft;          // İlk alt borunun X'i
        int topStartLeft;             // İlk üst borunun X'i (çapraz: bottomStartLeft + spacing/2)

        // Alternatif yükseklik için temel parametreler
        const int minEdgeMargin = 60; // Tepe/zeminde minimum boru kalınlığı
        const int altJitter = 15;     // Küçük sapma (±)
        int patternIndexBottom = 0;   // Recycle sırasında alternatifliği sürdürmek için
        int patternIndexTop = 0;

        // Kuş başlangıcı
        int startBirdLeft;
        int startBirdTop;

        public FlappyBird()
        {
            InitializeComponent();

            ustBorular = new[] { üstBoru, üstBoru2, üstBoru3, üstBoru4, üstBoru5 };
            altBorular = new[] { altBoru, altBoru2, altBoru3, altBoru4, altBoru5 };

            int pairCount = Math.Min(ustBorular.Length, altBorular.Length);
            pipePassed = new bool[pairCount];
            startUstLeft = new int[ustBorular.Length];
            startAltLeft = new int[altBorular.Length];
            pairGapSize = new int[Math.Max(ustBorular.Length, altBorular.Length)];

            // Restart için X'leri sakla
            for (int i = 0; i < ustBorular.Length; i++) startUstLeft[i] = ustBorular[i].Left;
            for (int i = 0; i < altBorular.Length; i++) startAltLeft[i] = altBorular[i].Left;

            // Deseni kur
            BuildPatternInitial();

            startBirdLeft = bird.Left;
            startBirdTop = bird.Top;

            this.KeyPreview = true;
            time.Interval = 20;
            time.Tick -= time_Tick;
            time.Tick += time_Tick;
            time.Enabled = true;

            skorText.Text = "Score: 0";
        }

        // İlk yerleşim: altlar eşit aralıklı; üstler aynı aralıkta fakat spacing/2 kaydırılmış (çapraz)
        private void BuildPatternInitial()
        {
            int clientW = this.ClientSize.Width;
            int groundTop = zemin.Top;

            // Alt dizisinden eşit aralığı belirle (ekran genişliğine göre)
            int countBottom = altBorular.Length;
            int countTop = ustBorular.Length;

            bottomSpacing = Math.Max(180, clientW / (countBottom + 1)); // eşit aralık
            topSpacing = bottomSpacing;

            bottomStartLeft = bottomSpacing;                   // ilk alt sütun
            topStartLeft = bottomStartLeft + bottomSpacing / 2; // üstler yarım spacing kaydırılmış

            // Alternatif yükseklik temel değerleri
            int usableHeight = groundTop - minEdgeMargin - minGap - minEdgeMargin;
            int mid = usableHeight / 2;            // alt yüksekliği için merkez
            int delta = Math.Max(40, usableHeight / 4); // yüksek-alçak farkı

            // Alt boruları diz ve yükseklikleri alternatif + jitter ayarla
            for (int i = 0; i < countBottom; i++)
            {
                var alt = altBorular[i];
                int left = bottomStartLeft + i * bottomSpacing;
                int isHigh = ((i % 2) == 0) ? 1 : -1; // alternatif: yüksek/alçak
                int baseHeight = mid + isHigh * delta;
                int height = Clamp(baseHeight + random.Next(-altJitter, altJitter + 1),
                                   minEdgeMargin, groundTop - minGap - minEdgeMargin);

                alt.Left = left;
                alt.Width = alt.Width; // mevcut genişlik korunur
                alt.Height = height;
                alt.Top = groundTop - alt.Height;
            }

            // Üst boruları diz ve en yakın alt boruya göre tamamlayıcı yükseklik ver
            for (int i = 0; i < countTop; i++)
            {
                var ust = ustBorular[i];
                int left = topStartLeft + i * topSpacing;

                // En yakın alt boruyu bul
                int nearestBottom = GetNearestBottomIndex(left);
                int gap = pairGapSize[i] = random.Next(minGap, maxGap + 1);

                int bottomHeight = altBorular[nearestBottom].Height;
                int topHeight = Clamp(groundTop - (bottomHeight + gap),
                                      minEdgeMargin, groundTop - minEdgeMargin);

                ust.Left = left;
                ust.Top = 0;
                ust.Height = topHeight;
            }

            // Alternatiflik sayaçlarını sıfırla
            patternIndexBottom = countBottom % 2;
            patternIndexTop = countTop % 2;

            // Skor geçiş tespiti için sıfırla
            
        }

        private int GetNearestBottomIndex(int x)
        {
            int bestIdx = 0;
            int bestDist = int.MaxValue;
            for (int i = 0; i < altBorular.Length; i++)
            {
                int d = Math.Abs((altBorular[i].Left + altBorular[i].Width / 2) - (x + 0));
                if (d < bestDist) { bestDist = d; bestIdx = i; }
            }
            return bestIdx;
        }

        private static int Clamp(int v, int lo, int hi) => (v < lo) ? lo : (v > hi ? hi : v);

        private void time_Tick(object sender, EventArgs e)
        {
            bird.Top += gravity;

            // Hareket
            for (int i = 0; i < ustBorular.Length; i++) ustBorular[i].Left -= pipeSpeed;
            for (int i = 0; i < altBorular.Length; i++) altBorular[i].Left -= pipeSpeed;

            // Skor (üst sütun bazlı)
            int pairCount = Math.Min(ustBorular.Length, altBorular.Length);
            for (int i = 0; i < pairCount; i++)
            {
                if (ustBorular[i].Right < bird.Left && !pipePassed[i])
                {
                    score++;
                    pipePassed[i] = true;
                    skorText.Text = "Score: " + score;
                }
            }

            // Geri dönüş: altlar ve üstler ayrı akışta spacing korunarak
            for (int i = 0; i < altBorular.Length; i++) RecycleBottomIfNeeded(i);
            for (int i = 0; i < ustBorular.Length; i++) RecycleTopIfNeeded(i);

            // Çarpışma
            foreach (var p in ustBorular) if (bird.Bounds.IntersectsWith(p.Bounds)) { EndGame(); return; }
            foreach (var p in altBorular) if (bird.Bounds.IntersectsWith(p.Bounds)) { EndGame(); return; }
            if (bird.Bounds.IntersectsWith(zemin.Bounds) || bird.Top < 0) { EndGame(); return; }

            // Zorluk
            if (score > 5) pipeSpeed = 6;
            if (score > 10) pipeSpeed = 7;
            if (score > 20) pipeSpeed = 8;
        }

        private void RecycleBottomIfNeeded(int i)
        {
            var alt = altBorular[i];
            if (alt.Right >= 0) return;

            // En sağdaki alt borunun solundan sonra sabit spacing ile yerleştir
            int lastLeft = altBorular.Max(b => b.Left);
            int newLeft = lastLeft + bottomSpacing;

            int groundTop = zemin.Top;
            int usableHeight = groundTop - minEdgeMargin - minGap - minEdgeMargin;
            int mid = usableHeight / 2;
            int delta = Math.Max(40, usableHeight / 4);

            int isHigh = ((patternIndexBottom++ % 2) == 0) ? 1 : -1;
            int baseHeight = mid + isHigh * delta;
            int height = Clamp(baseHeight + random.Next(-altJitter, altJitter + 1),
                               minEdgeMargin, groundTop - minGap - minEdgeMargin);

            alt.Left = newLeft;
            alt.Height = height;
            alt.Top = groundTop - alt.Height;
        }

        private void RecycleTopIfNeeded(int i)
        {
            var ust = ustBorular[i];
            if (ust.Right >= 0) return;

            int lastLeft = ustBorular.Max(b => b.Left);
            int newLeft = lastLeft + topSpacing;

            // En yakın alt boruya göre tamamlayıcı üst yüksekliği hesapla
            int nearestBottom = GetNearestBottomIndex(newLeft);
            int groundTop = zemin.Top;

            int gap = pairGapSize[i] = random.Next(minGap, maxGap + 1);
            int bottomHeight = altBorular[nearestBottom].Height;

            int topHeight = Clamp(groundTop - (bottomHeight + gap),
                                  minEdgeMargin, groundTop - minEdgeMargin);

            ust.Left = newLeft;
            ust.Top = 0;
            ust.Height = topHeight;

            // Skor penceresi için senkron sayaç
            // (Üst sütun aşıldığında sayılıyor, dizi taşınırken sıfırlanır)
            int pairCount = Math.Min(ustBorular.Length, altBorular.Length);
            if (i < pairCount) pipePassed[i] = false;
        }

        private void gamekeyisdown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up) gravity = -10;
            if (e.KeyCode == Keys.R && isGameOver) RestartGame();
        }

        private void gamekeyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up) gravity = 8;
        }

        private void EndGame()
        {
            time.Stop();
            isGameOver = true;
            skorText.Text = $"Game Over! Score: {score}  -  Restart: R";
        }

        private void RestartGame()
        {
            bird.Left = startBirdLeft;
            bird.Top = startBirdTop;

            // Deseni baştan kur (eşit spacing + çapraz üstler)
            BuildPatternInitial();

            score = 0;
            pipeSpeed = 5;
            isGameOver = false;
            gravity = 8;

            skorText.Text = "Score: 0";
            time.Start();
        }
    }
}