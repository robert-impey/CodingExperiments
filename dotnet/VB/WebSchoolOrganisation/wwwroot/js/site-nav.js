// site-nav.js - Pure JavaScript navigation for accessible links
document.addEventListener('DOMContentLoaded', function() {
    const navElement = document.querySelector('[data-site-nav]');
    if (navElement) {
        const links = [
            { href: '/', text: 'Home' },
            { href: '/about.html', text: 'About' },
            { href: '/teachers.html', text: 'Teachers' }
        ];

        navElement.innerHTML = '';
        links.forEach(link => {
            const a = document.createElement('a');
            a.href = link.href;
            a.textContent = link.text;
            navElement.appendChild(a);
        });
    }
});
