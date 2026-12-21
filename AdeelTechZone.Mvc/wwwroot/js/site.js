// Small progressive enhancements for the storefront.
document.addEventListener('click', (event) => {
  const trigger = event.target.closest('[data-confirm]');
  if (trigger && !window.confirm(trigger.getAttribute('data-confirm') || 'Are you sure?')) {
    event.preventDefault();
  }
});
