// اختبار سريع لنظام المودالات المتداخلة

// اختبار 1: التحقق من عدم وجود مودال صورة مفتوح
function testNoImageModal() {
    const imageModal = $('#imageModal');
    if (imageModal.length === 0) {
        return true;
    } else {
        return false;
    }
}

// اختبار 2: التحقق من الـ z-index
function testZIndex() {
    const imageModal = $('#imageModal');
    if (imageModal.length > 0) {
        const zIndex = parseInt(imageModal.css('z-index'));
        if (zIndex >= 9999) {
            return true;
        } else {
            return false;
        }
    }
    return true;
}

// اختبار 3: التحقق من عدم تكرار الصور
function testNoDuplicateImages() {
    const imageModal = $('#imageModal');
    if (imageModal.length > 0) {
        const images = imageModal.find('.modal-body img');
        if (images.length <= 1) {
            return true;
        } else {
            return false;
        }
    }
    return true;
}

// تشغيل الاختبارات
function runTests() {
    
    const test1 = testNoImageModal();
    const test2 = testZIndex();
    const test3 = testNoDuplicateImages();
    
    if (test1 && test2 && test3) {
    } else {
    }
}

// تشغيل الاختبارات عند تحميل الصفحة
$(document).ready(function() {
    setTimeout(runTests, 1000);
});

// تصدير الدوال للاستخدام الخارجي
window.modalTests = {
    testNoImageModal,
    testZIndex,
    testNoDuplicateImages,
    runTests
};
