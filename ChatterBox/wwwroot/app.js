window.scrollToBottom = (element) => {
    if (element) {
        setTimeout(() => {
            element.scrollTop = element.scrollHeight;
        }, 0);
    }
};

window.playNotificationSound = () => {
    try {
        const audio = new Audio('/sounds/notification.mp3');
        audio.volume = 0.25;
        audio.play().catch(() => { /* Handle autoplay restrictions */ });
    } catch (error) {
        console.error('Error playing notification sound:', error);
    }
};

