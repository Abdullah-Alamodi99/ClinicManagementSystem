
(function ($) {
    function replaceDropdownHtml(html, targetId) {
        var $frag = $(html);
        var $newDropdown = $frag.filter('.notification-dropdown');
        if (!$newDropdown.length) $newDropdown = $frag.find('.notification-dropdown').first();
        if ($newDropdown.length) {
            $('#' + targetId).find('.notification-dropdown').first().replaceWith($newDropdown);
            bindNotificationHandlers();
        }
    }

    function refreshFragment() {
        return $.get('/Notification/Fragment')
            .done(function (html) {
                replaceDropdownHtml(html, 'notifications-desktop');
                replaceDropdownHtml(html, 'notifications-mobile');
            })
            .fail(function () { console.error('Failed to refresh notifications fragment'); });
    }

    function refreshUnreadCount() {
        return $.get('/Notification/UnreadCount')
            .done(function (res) {
                var count = res && res.count ? res.count : 0;
                var $anchor = $('#notificationsDropdown');
                var $badge = $anchor.find('.badge.bg-danger');
                if (count > 0) {
                    if ($badge.length) $badge.text(count);
                    else $anchor.append('<span class="badge bg-danger rounded-pill position-absolute" style="top:0; right:0; transform: translate(40%, -40%); font-size:0.65rem;">' + count + '</span>');
                } else {
                    $badge.remove();
                }
            })
            .fail(function () { console.error('Failed to get unread count'); });
    }

    function bindNotificationHandlers() {
        $(document).off('click.notifications', '.notification-link').on('click.notifications', '.notification-link', function (e) {
            e.preventDefault();
            var $el = $(this);
            var id = $el.data('id');
            var url = $el.data('url') || '#';

            $.ajax({
                url: '/Notification/MarkAsRead',
                type: 'POST',
                data: { id: id },
            }).done(function () {
                if (url && url !== '#') window.location.href = url;
                else {
                    $el.find('.badge').remove();
                    refreshUnreadCount();
                    window.location.href = "/Notification/Index";
                }
            }).fail(function () {
                console.error('Failed to mark notification as read.');
            });
        });
    }


    window.notifications = {
        refreshFragment: refreshFragment,
        refreshUnreadCount: refreshUnreadCount,
        bindHandlers: bindNotificationHandlers
    };

    $(function () { bindNotificationHandlers(); });
})(jQuery);

$(document).on('submit', '.mark-as-read-form', function (e) {
    e.preventDefault();

    var $form = $(this);
    var id = $form.data('id') || $form.find('input[name="id"]').val();
    if (!id) return;

    $.ajax({
        url: $form.attr('action') || '/Notification/MarkAsRead',
        type: 'POST',
        data: { id: id },
    }).done(function (res) {
        if (res && res.success) {

            $form.remove();
            var $card = $form.closest('.notification-card');
            $card.removeClass('bg-light-subtle border-start border-4 border-primary').addClass('bg-white');
            $card.find('.card-title').removeClass('fw-semibold text-dark').addClass('text-secondary');
            $card.find('.badge').remove();

            if (window.notifications && window.notifications.refreshUnreadCount) {
                window.notifications.refreshUnreadCount();
            }
        } else {
            location.reload();
        }
    }).fail(function () {
        console.error('Failed to mark notification as read.');
        toastr.error('فشل وضع الإشعار كمقروء');
    });
});

$(document).on('submit', '#mark-all-as-read-form', function (e) {
    e.preventDefault();
    var $form = $(this);
    var url = $form.attr('action') || '/Notification/MarkAllAsRead';

    $.ajax({
        url: url,
        type: 'POST',
    }).done(function (res) {
        if (res && res.success) {
            $('.notification-card').each(function () {
                var $card = $(this);
                $card.removeClass('bg-light-subtle border-start border-4 border-primary').addClass('bg-white');
                $card.find('.card-title').removeClass('fw-semibold text-dark').addClass('text-secondary');
                $card.find('.badge').remove();
                $card.find('.mark-as-read-form').remove();
            });
            if (window.notifications && window.notifications.refreshUnreadCount) {
                window.notifications.refreshUnreadCount();
            }
        } else {
            location.reload();
        }
    }).fail(function () {
        console.error('Failed to mark all notifications as read.');
        toastr.error('فشل وضع الإشعارات كمقروءه');
    });
});