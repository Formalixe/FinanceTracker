window.flappyBird = {
    canvas: null,
    ctx: null,
    animationId: null,
    game: null,
    dotNetRef: null,
    handleKeyDown: null,
    handleClick: null,

    init: function (canvasId, dotNetRef) {
        this.dotNetRef = dotNetRef;
        this.canvas = document.getElementById(canvasId);
        if (!this.canvas) {
            console.error('Canvas not found:', canvasId);
            return;
        }
        this.ctx = this.canvas.getContext('2d');
        this.canvas.width = 400;
        this.canvas.height = 600;

        // Удаляем старые обработчики если есть
        this.cleanup();

        // Создаём новые
        this.handleKeyDown = (e) => {
            if (e.code === 'Space') {
                e.preventDefault();
                this.jump();
            }
        };
        this.handleClick = () => this.jump();

        document.addEventListener('keydown', this.handleKeyDown);
        this.canvas.addEventListener('mousedown', this.handleClick);
        this.canvas.addEventListener('touchstart', this.handleClick);

        this.resetGame();
        this.drawStartScreen();
        console.log('Flappy Bird initialized');
    },

    cleanup: function () {
        if (this.animationId) {
            cancelAnimationFrame(this.animationId);
            this.animationId = null;
        }
        if (this.handleKeyDown) {
            document.removeEventListener('keydown', this.handleKeyDown);
        }
        if (this.canvas && this.handleClick) {
            this.canvas.removeEventListener('mousedown', this.handleClick);
            this.canvas.removeEventListener('touchstart', this.handleClick);
        }
    },

    resetGame: function () {
        this.game = {
            canvas: this.canvas,  
            bird: { x: 80, y: 250, velocity: 0, radius: 15 },
            pipes: [],
            score: 0,
            bestScore: parseInt(localStorage.getItem('flappy_best') || '0'),
            gravity: 0.15,
            jumpForce: -4,
            pipeWidth: 50,
            pipeGap: 140,
            pipeSpeed: 2,
            frameCount: 0,
            state: 'start'
        };
    },
    jump: function () {
        if (!this.game) {
            console.log('Game not initialized');
            return;
        }
        console.log('Jump! State:', this.game.state);

        if (this.game.state === 'start') {
            this.game.state = 'playing';
            this.gameLoop();
        } else if (this.game.state === 'playing') {
            this.game.bird.velocity = this.game.jumpForce;
        } else if (this.game.state === 'gameover') {
            this.resetGame();
            this.drawStartScreen();
        }
    },

    gameLoop: function () {
        const self = this;
        function loop() {
            if (self.game.state !== 'playing') return;
            self.update();
            self.draw();
            self.animationId = requestAnimationFrame(loop);
        }
        loop();
    },

    update: function () {
        const g = this.game;
        const bird = g.bird;

        bird.velocity += g.gravity;
        bird.y += bird.velocity;

        g.frameCount++;
        if (g.frameCount % 90 === 0) {
            const minPipeHeight = 50;
            const maxPipeHeight = g.canvas.height - g.pipeGap - minPipeHeight - 80;
            const topHeight = Math.random() * (maxPipeHeight - minPipeHeight) + minPipeHeight;

            g.pipes.push({
                x: g.canvas.width,
                topHeight: topHeight,
                bottomY: topHeight + g.pipeGap,
                passed: false
            });
        }

        for (let i = g.pipes.length - 1; i >= 0; i--) {
            const pipe = g.pipes[i];
            pipe.x -= g.pipeSpeed;

            if (!pipe.passed && pipe.x + g.pipeWidth < bird.x) {
                pipe.passed = true;
                g.score++;
            }

            if (pipe.x + g.pipeWidth < 0) {
                g.pipes.splice(i, 1);
            }
        }

        if (this.checkCollision()) {
            this.gameOver();
        }
    },

    checkCollision: function () {
        const g = this.game;
        const bird = g.bird;

        if (bird.y + bird.radius > g.canvas.height - 80 || bird.y - bird.radius < 0) {
            return true;
        }

        for (const pipe of g.pipes) {
            if (bird.x + bird.radius > pipe.x && bird.x - bird.radius < pipe.x + g.pipeWidth) {
                if (bird.y - bird.radius < pipe.topHeight || bird.y + bird.radius > pipe.bottomY) {
                    return true;
                }
            }
        }

        return false;
    },

    gameOver: function () {
        this.game.state = 'gameover';
        if (this.game.score > this.game.bestScore) {
            this.game.bestScore = this.game.score;
            localStorage.setItem('flappy_best', this.game.bestScore.toString());
        }
        this.draw();
        if (this.dotNetRef) {
            this.dotNetRef.invokeMethodAsync('OnGameOver', this.game.score);
        }
    },

    drawStartScreen: function () {
        const ctx = this.ctx;
        const w = this.canvas.width;
        const h = this.canvas.height;

        const gradient = ctx.createLinearGradient(0, 0, 0, h);
        gradient.addColorStop(0, '#70c5ce');
        gradient.addColorStop(1, '#a8e6cf');
        ctx.fillStyle = gradient;
        ctx.fillRect(0, 0, w, h);

        ctx.fillStyle = '#ded895';
        ctx.fillRect(0, h - 80, w, 80);
        ctx.fillStyle = '#73bf2e';
        ctx.fillRect(0, h - 80, w, 15);

        this.drawBird(80, 250);

        ctx.fillStyle = '#ffffff';
        ctx.font = 'bold 36px Arial';
        ctx.textAlign = 'center';
        ctx.fillText('Flappy Bird', w / 2, 120);

        ctx.font = '18px Arial';
        ctx.fillText('Нажмите "Начать" или пробел', w / 2, h / 2 + 50);
        ctx.fillText('Лучший счёт: ' + this.game.bestScore, w / 2, h / 2 + 90);
    },

    draw: function () {
        const ctx = this.ctx;
        const g = this.game;
        const w = this.canvas.width;
        const h = this.canvas.height;

        const gradient = ctx.createLinearGradient(0, 0, 0, h);
        gradient.addColorStop(0, '#70c5ce');
        gradient.addColorStop(1, '#a8e6cf');
        ctx.fillStyle = gradient;
        ctx.fillRect(0, 0, w, h);

        ctx.fillStyle = '#73bf2e';
        ctx.strokeStyle = '#558b20';
        ctx.lineWidth = 3;
        for (const pipe of g.pipes) {
            ctx.fillRect(pipe.x, 0, g.pipeWidth, pipe.topHeight);
            ctx.strokeRect(pipe.x, 0, g.pipeWidth, pipe.topHeight);
            ctx.fillRect(pipe.x - 5, pipe.topHeight - 25, g.pipeWidth + 10, 25);
            ctx.strokeRect(pipe.x - 5, pipe.topHeight - 25, g.pipeWidth + 10, 25);

            ctx.fillRect(pipe.x, pipe.bottomY, g.pipeWidth, h - pipe.bottomY - 80);
            ctx.strokeRect(pipe.x, pipe.bottomY, g.pipeWidth, h - pipe.bottomY - 80);
            ctx.fillRect(pipe.x - 5, pipe.bottomY, g.pipeWidth + 10, 25);
            ctx.strokeRect(pipe.x - 5, pipe.bottomY, g.pipeWidth + 10, 25);
        }

        ctx.fillStyle = '#ded895';
        ctx.fillRect(0, h - 80, w, 80);
        ctx.fillStyle = '#73bf2e';
        ctx.fillRect(0, h - 80, w, 15);

        this.drawBird(g.bird.x, g.bird.y);

        ctx.fillStyle = '#ffffff';
        ctx.font = 'bold 48px Arial';
        ctx.textAlign = 'center';
        ctx.strokeStyle = '#000000';
        ctx.lineWidth = 3;
        ctx.strokeText(g.score, w / 2, 80);
        ctx.fillText(g.score, w / 2, 80);

        if (g.state === 'gameover') {
            ctx.fillStyle = 'rgba(0, 0, 0, 0.5)';
            ctx.fillRect(0, 0, w, h);

            ctx.fillStyle = '#ffffff';
            ctx.font = 'bold 40px Arial';
            ctx.fillText('Game Over', w / 2, h / 2 - 40);

            ctx.font = '24px Arial';
            ctx.fillText('Счёт: ' + g.score, w / 2, h / 2 + 10);
            ctx.fillText('Лучший: ' + g.bestScore, w / 2, h / 2 + 50);

            ctx.font = '18px Arial';
            ctx.fillText('Нажмите для рестарта', w / 2, h / 2 + 100);
        }
    },

    drawBird: function (x, y) {
        const ctx = this.ctx;

        ctx.fillStyle = '#ffd700';
        ctx.beginPath();
        ctx.arc(x, y, 15, 0, Math.PI * 2);
        ctx.fill();
        ctx.strokeStyle = '#000000';
        ctx.lineWidth = 2;
        ctx.stroke();

        ctx.fillStyle = '#ffffff';
        ctx.beginPath();
        ctx.arc(x + 6, y - 4, 5, 0, Math.PI * 2);
        ctx.fill();
        ctx.fillStyle = '#000000';
        ctx.beginPath();
        ctx.arc(x + 7, y - 4, 2.5, 0, Math.PI * 2);
        ctx.fill();

        ctx.fillStyle = '#ff6600';
        ctx.beginPath();
        ctx.moveTo(x + 12, y);
        ctx.lineTo(x + 22, y + 2);
        ctx.lineTo(x + 12, y + 6);
        ctx.closePath();
        ctx.fill();
        ctx.stroke();

        ctx.fillStyle = '#ffaa00';
        ctx.beginPath();
        ctx.ellipse(x - 5, y + 3, 8, 5, 0, 0, Math.PI * 2);
        ctx.fill();
        ctx.stroke();
    },

    destroy: function () {
        this.cleanup();
        this.game = null;
        this.dotNetRef = null;
    }
};