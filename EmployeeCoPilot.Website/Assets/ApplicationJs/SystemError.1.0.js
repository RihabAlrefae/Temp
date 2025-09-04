function beginFormInit(data) {

    //populate the content html
    document.getElementById('mainContent').innerHTML = data.contentHTML;
}

//Copy Error ID Starts here
// Initialize page
document.addEventListener('DOMContentLoaded', function () {
    // Set error ID
    const errorId = generateErrorId();
    document.getElementById('errorId').textContent = errorId;

    // Update support email link
    const supportLink = document.querySelector('.dld-error-btn-support');
    supportLink.href = `mailto:support@example.com?subject=Error Report - ${errorId}&body=Error ID: ${errorId}%0D%0A%0D%0APlease describe what you were doing when this error occurred:%0D%0A`;

    // Set error time
    const now = new Date();
    document.getElementById('errorTime').textContent = now.toLocaleString();

    // Add hover effect to card
    const card = document.querySelector('.dld-error-card');

    card.addEventListener('mouseenter', function () {
        this.style.transform = 'translateY(-5px)';
    });

    card.addEventListener('mouseleave', function () {
        this.style.transform = 'translateY(0)';
    });

    // Add click animation to buttons
    const buttons = document.querySelectorAll('.dld-error-btn-primary, .dld-error-btn-secondary, .dld-error-btn-support');

    buttons.forEach(button => {
        button.addEventListener('click', function (e) {
            // Create ripple effect
            const ripple = document.createElement('span');
            const rect = this.getBoundingClientRect();
            const size = Math.max(rect.width, rect.height);
            const x = e.clientX - rect.left - size / 2;
            const y = e.clientY - rect.top - size / 2;

            ripple.style.cssText = `
                        position: absolute;
                        width: ${size}px;
                        height: ${size}px;
                        left: ${x}px;
                        top: ${y}px;
                        background: rgba(255, 255, 255, 0.5);
                        border-radius: 50%;
                        transform: scale(0);
                        animation: ripple 0.6s linear;
                        pointer-events: none;
                    `;

            this.style.position = 'relative';
            this.style.overflow = 'hidden';
            this.appendChild(ripple);

            setTimeout(() => ripple.remove(), 600);
        });
    });
});