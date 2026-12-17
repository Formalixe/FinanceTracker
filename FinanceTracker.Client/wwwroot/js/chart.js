window.categoryChart = {
    instance: null,
    retryCount: 0,
    maxRetries: 5,

    init: function (canvasId, labels, data, colors, totalAmount) {
        const ctx = document.getElementById(canvasId);
        
        if (!ctx) {
            console.warn(`[ChartJS] Canvas '${canvasId}' not found. Retry ${this.retryCount + 1}/${this.maxRetries}`);
            
            // Рекурсивная повторная попытка
            if (this.retryCount < this.maxRetries) {
                this.retryCount++;
                setTimeout(() => this.init(canvasId, labels, data, colors, totalAmount), 200);
            } else {
                console.error("[ChartJS] Max retries reached. Giving up.");
                this.retryCount = 0;
            }
            return;
        }

        // Сброс счетчика при успешном нахождении элемента
        this.retryCount = 0;

        // Уничтожаем старый график
        if (this.instance) {
            this.instance.destroy();
            this.instance = null;
        }

        // Плагин текста в центре
        const centerTextPlugin = {
            id: 'centerText',
            beforeDraw: function(chart) {
                var width = chart.width, height = chart.height, ctx = chart.ctx;
                ctx.restore();
                
                var formattedAmount = totalAmount.toLocaleString('ru-RU');
                var baseFontSize = Math.min(height / 4, 32); // Ограничиваем макс размер
                
                if (formattedAmount.length > 6) {
                    baseFontSize = baseFontSize * (6 / formattedAmount.length);
                }
                
                ctx.textBaseline = "middle";
                ctx.textAlign = "center";
                ctx.fillStyle = "#333";
                ctx.font = "bold " + baseFontSize + "px sans-serif";
                ctx.fillText(formattedAmount + " ₽", width / 2, height / 2 - (baseFontSize * 0.6));
                
                ctx.font = "normal " + (baseFontSize * 0.5) + "px sans-serif";
                ctx.fillStyle = "#888";
                ctx.fillText("Потрачено", width / 2, height / 2 + (baseFontSize * 0.6));
                ctx.save();
            }
        };

        try {
            this.instance = new Chart(ctx, {
                type: 'doughnut',
                data: {
                    labels: labels,
                    datasets: [{
                        data: data,
                        backgroundColor: colors,
                        borderWidth: 2,
                        borderColor: '#ffffff'
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    cutout: '70%',
                    animation: { duration: 800 },
                    plugins: {
                        legend: { display: false },
                        tooltip: { enabled: true }
                    }
                },
                plugins: [centerTextPlugin]
            });
            console.log('[ChartJS] Successfully initialized.');
        } catch (e) {
            console.error('[ChartJS] Init error:', e);
        }
    },

    destroy: function () {
        if (this.instance) {
            this.instance.destroy();
            this.instance = null;
        }
        this.retryCount = 0;
    }
};