// Simple i18n implementation for the project
window.i18n = {
    // Simple translation function
    t: function(key, options = {}) {
        // Try to get from window.localizerStrings first
        if (window.localizerStrings && window.localizerStrings[key]) {
            return window.localizerStrings[key];
        }
        
        // Fallback to key if not found
        return key;
    },
    
    // Initialize function
    init: function() {
    }
};

// Initialize on load
document.addEventListener('DOMContentLoaded', function() {
    window.i18n.init();
});
