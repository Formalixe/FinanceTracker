// Глобальный слушатель нажатия клавиш
window.financeTrackerKeyboard = {
    handler: null,
    
    // Подключить слушатель
    attach: function (dotNetRef) {
        this.handler = function (e) {
            if (e.key === 'Escape') {
                dotNetRef.invokeMethodAsync('OnEscapePressed');
            }
        };
        document.addEventListener('keydown', this.handler);
    },
    
    // Отключить слушатель
    detach: function () {
        if (this.handler) {
            document.removeEventListener('keydown', this.handler);
            this.handler = null;
        }
    }
};