window.addEventListener('scroll', function () {
    const shrunk = window.scrollY > 10;
    document.getElementById('site-header').classList.toggle('shrunk', shrunk);
    document.getElementById('logo-area').classList.toggle('shrunk', shrunk);
    document.getElementById('site-menu').classList.toggle('shrunk', shrunk);
});