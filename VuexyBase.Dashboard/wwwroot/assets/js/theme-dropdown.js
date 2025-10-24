/**
 * =================================================================================
 * THEME DROPDOWN MANAGEMENT
 * =================================================================================
 * إدارة dropdown تغيير الثيم في الهيدر
 * =================================================================================
 */

/**
 * ✨ تهيئة dropdown تغيير الثيم بنفس التصميم المطلوب
 */
function initializeThemeDropdown() {
    // تهيئة dropdown الثيم
    
    const themeDropdownToggle = document.getElementById('themeDropdownToggle');
    const themeIcon = document.getElementById('themeIcon');
    const themeOptions = document.querySelectorAll('.theme-option');
    
    if (!themeDropdownToggle || !themeIcon || !themeOptions.length) {
        // عناصر dropdown الثيم غير موجودة
        return;
    }
    
    // الحصول على الثيم الحالي من localStorage
    const currentTheme = localStorage.getItem('templateCustomizer-' + templateName + '--Style') || 'light';
    
    // تحديث الواجهة حسب الثيم الحالي
    updateThemeDropdown(currentTheme);
    
    // إضافة event listeners لخيارات الثيم
    themeOptions.forEach(option => {
        option.addEventListener('click', function(e) {
            e.preventDefault();
            const selectedTheme = this.getAttribute('data-theme');
            
            // تغيير الثيم
            
            // تحديث الثيم
            changeTheme(selectedTheme);
            
            // تحديث الواجهة
            updateThemeDropdown(selectedTheme);
            
            // إغلاق dropdown
            const dropdown = bootstrap.Dropdown.getInstance(themeDropdownToggle);
            if (dropdown) {
                dropdown.hide();
            }
        });
    });
    
    // تم تهيئة dropdown الثيم بنجاح
}

/**
 * تحديث dropdown الثيم حسب الثيم المحدد
 */
function updateThemeDropdown(theme) {
    const themeIcon = document.getElementById('themeIcon');
    const themeOptions = document.querySelectorAll('.theme-option');
    
    if (!themeIcon || !themeOptions.length) return;
    
    // تحديث الأيقونة الرئيسية
    themeIcon.className = 'ti ti-md';
    if (theme === 'dark') {
        themeIcon.classList.add('ti-moon');
    } else if (theme === 'system') {
        themeIcon.classList.add('ti-device-desktop');
    } else {
        themeIcon.classList.add('ti-sun');
    }
    
    // تحديث الخيارات النشطة
    themeOptions.forEach(option => {
        option.classList.remove('active');
        if (option.getAttribute('data-theme') === theme) {
            option.classList.add('active');
        }
    });
}

/**
 * تغيير الثيم فعلياً
 */
function changeTheme(theme) {
    // استخدام templateCustomizer إذا كان متاحاً
    if (window.templateCustomizer) {
        if (theme === 'system') {
            // تحديد الثيم حسب النظام
            const prefersDark = window.matchMedia('(prefers-color-scheme: dark)').matches;
            window.templateCustomizer.setStyle(prefersDark ? 'dark' : 'light');
        } else {
            window.templateCustomizer.setStyle(theme);
        }
    } else {
        // الطريقة اليدوية
        toggleThemeManually(theme);
    }
    
    // حفظ الثيم في localStorage
    localStorage.setItem('templateCustomizer-' + templateName + '--Style', theme);
}

/**
 * تغيير الثيم يدوياً (fallback)
 */
function toggleThemeManually(theme) {
    const html = document.documentElement;
    
    if (theme === 'system') {
        const prefersDark = window.matchMedia('(prefers-color-scheme: dark)').matches;
        theme = prefersDark ? 'dark' : 'light';
    }
    
    if (theme === 'dark') {
        html.classList.add('dark-style');
        html.setAttribute('data-theme', 'dark');
    } else {
        html.classList.remove('dark-style');
        html.setAttribute('data-theme', 'light');
    }
}

// ✨ مراقبة تغيير ثيم النظام
if (window.matchMedia) {
    window.matchMedia('(prefers-color-scheme: dark)').addEventListener('change', function(e) {
        const currentTheme = localStorage.getItem('templateCustomizer-' + templateName + '--Style');
        if (currentTheme === 'system') {
            changeTheme('system');
            updateThemeDropdown('system');
        }
    });
}
