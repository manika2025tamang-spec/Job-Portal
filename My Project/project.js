// Mobile menu toggle
const navToggle = document.getElementById('navToggle');
const navLinks = document.querySelector('nav ul');

navToggle.addEventListener('click', () => {
  navLinks.classList.toggle('active');
});

// Form submit alert
const contactForm = document.getElementById('contactForm');
contactForm.addEventListener('submit', (e) => {
  e.preventDefault();
  alert('Thanks! Your message was sent.');
  contactForm.reset();
});
