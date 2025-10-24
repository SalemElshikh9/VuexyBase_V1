/**
 * =================================================================================
 * NOTIFICATION MANAGEMENT FUNCTIONS
 * =================================================================================
 * إدارة الإشعارات وحذفها وتمييزها كمقروءة
 * =================================================================================
 */

// Delete notification function
function DeleteNotification(id) {
    $.ajax({
        url: "/AdminNotification/Delete",
        type: "POST",
        dataType: "json",
        data: {
            id: id
        },
        success: function (result) {
            document.getElementById(`item-${id}`).style.display = "none";
        },
        failure: function (info) {
            // Handle failure if needed
        }
    });
}

// Mark all notifications as read
document.addEventListener('DOMContentLoaded', function() {
    const markAllAsReadBtn = document.getElementById("MarkAllAsRead");
    if (markAllAsReadBtn) {
        markAllAsReadBtn.addEventListener("click", function () {
            fetch('/AdminNotification/MarkAllAsRead', { method: "POST" })
                .then(response => response.json())
                .then(result => {
                    if (result === true) {
                        const notSeenElement = document.getElementById("NotSeenNotificationsNumber");
                        if (notSeenElement) {
                            notSeenElement.innerText = 0;
                        }
                    }
                })
                .catch(error => {
                    // Handle error silently
                });
        });
    }
});
