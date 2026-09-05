(function($) {
    $.fn.slides = function(option) {
        option = $.extend({}, $.fn.slides.option, option);
        return this.each(function() {
            $("." + option.container, $(this)).children().wrapAll('<ul class="slides_control"/>');
            var elem = $(this),
                control = $(".slides_control", elem),
                total = control.children().size(),
                width = control.children().outerWidth(),
                height = control.children().outerHeight(),
                start = option.start - 1,
                effect = option.effect.indexOf(",") < 0 ? option.effect : option.effect.replace(" ", "").split(",")[0],
                paginationEffect = option.effect.indexOf(",") < 0 ? effect : option.effect.replace(" ", "").split(",")[1],
                next = 0,
                prev = 0,
                number = 0,
                current = 0,
                loaded, active, clicked, position, direction, imageParent, pauseTimeout, playInterval;
            if (total < 2) {
                $("." + option.container, $(this)).fadeIn(option.fadeSpeed, option.fadeEasing, function() {
                    loaded = true;
                    option.slidesLoaded()
                });
                $("." + option.next + ", ." + option.prev).fadeOut(0);
                return false
            }

            function animate(direction, effect, clicked) {
                if (!active && loaded) {
                    active = true;
                    option.animationStart(current + 1);
                    switch (direction) {
                        case "next":
                            prev = current;
                            next = current + 1;
                            next = total === next ? 0 : next;
                            position = width * 2;
                            direction = -width * 2;
                            current = next;
                            break;
                        case "prev":
                            prev = current;
                            next = current - 1;
                            next = next === -1 ? total - 1 : next;
                            position = 0;
                            direction = 0;
                            current = next;
                            break;
                        case "pagination":
                            next = parseInt(clicked, 10);
                            prev = $("." + option.paginationClass + " li." + option.currentClass + " a", elem).attr("href").match("[^#/]+$");
                            if (next > prev) {
                                position = width * 2;
                                direction = -width * 2
                            } else {
                                position = 0;
                                direction = 0
                            }
                            current = next;
                            break
                    }
                    if (effect === "fade") {
                        if (option.crossfade) {
                            control.children(":eq(" + next + ")", elem).css({
                                zIndex: 10
                            }).fadeIn(option.fadeSpeed, option.fadeEasing, function() {
                                if (option.autoHeight) {
                                    control.animate({
                                        height: control.children(":eq(" + next + ")", elem).outerHeight()
                                    }, option.autoHeightSpeed, function() {
                                        control.children(":eq(" + prev + ")", elem).css({
                                            display: "none",
                                            zIndex: 0
                                        });
                                        control.children(":eq(" + next + ")", elem).css({
                                            zIndex: 0
                                        });
                                        option.animationComplete(next + 1);
                                        active = false
                                    })
                                } else {
                                    control.children(":eq(" + prev + ")", elem).css({
                                        display: "none",
                                        zIndex: 0
                                    });
                                    control.children(":eq(" + next + ")", elem).css({
                                        zIndex: 0
                                    });
                                    option.animationComplete(next + 1);
                                    active = false
                                }
                            })
                        } else {
                            control.children(":eq(" + prev + ")", elem).fadeOut(option.fadeSpeed, option.fadeEasing, function() {
                                if (option.autoHeight) {
                                    control.animate({
                                        height: control.children(":eq(" + next + ")", elem).outerHeight()
                                    }, option.autoHeightSpeed, function() {
                                        control.children(":eq(" + next + ")", elem).fadeIn(option.fadeSpeed, option.fadeEasing)
                                    })
                                } else {
                                    control.children(":eq(" + next + ")", elem).fadeIn(option.fadeSpeed, option.fadeEasing, function() {
                                        if ($.browser.msie) {
                                            $(this).get(0).style.removeAttribute("filter")
                                        }
                                    })
                                }
                                option.animationComplete(next + 1);
                                active = false
                            })
                        }
                    } else {
                        control.children(":eq(" + next + ")").css({
                            left: position,
                            display: "block"
                        });
                        if (option.autoHeight) {
                            control.animate({
                                left: direction,
                                height: control.children(":eq(" + next + ")").outerHeight()
                            }, option.slideSpeed, option.slideEasing, function() {
                                control.css({
                                    left: -width
                                });
                                control.children(":eq(" + next + ")").css({
                                    left: width,
                                    zIndex: 5
                                });
                                control.children(":eq(" + prev + ")").css({
                                    left: width,
                                    display: "none",
                                    zIndex: 0
                                });
                                option.animationComplete(next + 1);
                                active = false
                            })
                        } else {
                            control.animate({
                                left: direction
                            }, option.slideSpeed, option.slideEasing, function() {
                                control.css({
                                    left: -width
                                });
                                control.children(":eq(" + next + ")").css({
                                    left: width,
                                    zIndex: 5
                                });
                                control.children(":eq(" + prev + ")").css({
                                    left: width,
                                    display: "none",
                                    zIndex: 0
                                });
                                option.animationComplete(next + 1);
                                active = false
                            })
                        }
                    }
                    if (option.pagination) {
                        $("." + option.paginationClass + " li." + option.currentClass, elem).removeClass(option.currentClass);
                        $("." + option.paginationClass + " li:eq(" + next + ")", elem).addClass(option.currentClass)
                    }
                }
            }

            function stop() {
                clearInterval(elem.data("interval"))
            }

            function pause() {
                if (option.pause) {
                    clearTimeout(elem.data("pause"));
                    clearInterval(elem.data("interval"));
                    pauseTimeout = setTimeout(function() {
                        clearTimeout(elem.data("pause"));
                        playInterval = setInterval(function() {
                            animate("next", effect)
                        }, option.play);
                        elem.data("interval", playInterval)
                    }, option.pause);
                    elem.data("pause", pauseTimeout)
                } else {
                    stop()
                }
            }
            if (total < 2) {
                return
            }
            if (start < 0) {
                start = 0
            }
            if (start > total) {
                start = total - 1
            }
            if (option.start) {
                current = start
            }
            $("." + option.container, elem).css({
                overflow: "hidden",
                position: "relative"
            });
            control.children().css({
                position: "absolute",
                top: 0,
                left: control.children().outerWidth(),
                zIndex: 0,
                display: "none"
            });
            control.css({
                position: "relative",
                width: (width * 3),
                height: height,
                left: -width
            });
            $("." + option.container, elem).css({
                display: "block"
            });
            if (option.autoHeight) {
                control.children().css({
                    height: "auto"
                });
                control.animate({
                    height: control.children(":eq(" + start + ")").outerHeight()
                }, option.autoHeightSpeed)
            }
            if (option.preload && control.find("img:eq(" + start + ")").length) {
                if (undefined != option.preloadImage) {
                    $("." + option.container, elem).css({
                        background: "url(" + option.preloadImage + ") no-repeat 50% 50%"
                    })
                }
                var img = control.find("img:eq(" + start + ")").attr("src");
                if ($("img", elem).parent().attr("class") != "slides_control") {
                    imageParent = control.children(":eq(0)")[0].tagName.toLowerCase()
                } else {
                    imageParent = control.find("img:eq(" + start + ")")
                }(function(thisimg) {
                    control.find(imageParent + ":eq(" + start + ")").fadeIn(option.fadeSpeed, option.fadeEasing, function() {
                        $(thisimg).css({});
                        $("." + option.container, elem).css({
                            background: ""
                        });
                        loaded = true;
                        option.slidesLoaded()
                    })
                })(control.find("img:eq(" + start + ")"))
            } else {
                control.children(":eq(" + start + ")").fadeIn(option.fadeSpeed, option.fadeEasing, function() {
                    loaded = true;
                    option.slidesLoaded()
                })
            }
            if (option.bigTarget) {
                control.children().css({
                    cursor: "pointer"
                });
                control.children().click(function() {
                    animate("next", effect);
                    return false
                })
            }
            if (option.hoverPause && option.play) {
                control.bind("mouseover", function() {
                    stop()
                });
                control.bind("mouseleave", function() {
                    pause()
                })
            }
            if (option.generateNextPrev) {
                $("." + option.container, elem).after('<a href="#" class="' + option.prev + '">Prev</a>');
                $("." + option.prev, elem).after('<a href="#" class="' + option.next + '">Next</a>')
            }
            $("." + option.next, elem).click(function(e) {
                e.preventDefault();
                if (option.play) {
                    pause()
                }
                animate("next", effect)
            });
            $("." + option.prev, elem).click(function(e) {
                e.preventDefault();
                if (option.play) {
                    pause()
                }
                animate("prev", effect)
            });
            if (option.generatePagination) {
                if (option.prependPagination) {
                    elem.prepend("<ul class=" + option.paginationClass + "></ul>")
                } else {
                    elem.append("<ul class=" + option.paginationClass + "></ul>")
                }
                var Newpagenum = null;
                if (option.Newpage != null) {
                    var Newpagenum = option.Newpage.split(",")
                }
                control.children().each(function() {
                    if (option.Newpage != null) {
                        if (Newpagenum[number] == number + 1) {
                            $("." + option.paginationClass, elem).append('<li><a href="#' + number + '" title="ìŠ¬ë¼ì´ë“œ' + (number + 1) + 'íŽ˜ì´ì§€">' + (number + 1) + '<span class="bulNew"></span></a></li>')
                        } else {
                            $("." + option.paginationClass, elem).append('<li><a href="#' + number + '" title="ìŠ¬ë¼ì´ë“œ' + (number + 1) + 'íŽ˜ì´ì§€">' + (number + 1) + "</a></li>")
                        }
                    } else {
                        $("." + option.paginationClass, elem).append('<li><a href="#' + number + '" title="ìŠ¬ë¼ì´ë“œ' + (number + 1) + 'íŽ˜ì´ì§€">' + (number + 1) + "</a></li>")
                    }
                    number++
                })
            } else {
                $("." + option.paginationClass + " li a", elem).each(function() {
                    $(this).attr("href", "#" + number);
                    number++
                })
            }
            $("." + option.paginationClass + " li:eq(" + start + ")", elem).addClass(option.currentClass);
            $("." + option.paginationClass + " li a", elem).click(function() {
                if (option.play) {
                    pause()
                }
                clicked = $(this).attr("href").match("[^#/]+$");
                if (current != clicked) {
                    animate("pagination", paginationEffect, clicked)
                }
                return false
            });
            $("a.link", elem).click(function() {
                if (option.play) {
                    pause()
                }
                clicked = $(this).attr("href").match("[^#/]+$") - 1;
                if (current != clicked) {
                    animate("pagination", paginationEffect, clicked)
                }
                return false
            });
            if (option.play) {
                playInterval = setInterval(function() {
                    animate("next", effect)
                }, option.play);
                elem.data("interval", playInterval)
            }
        })
    };
    $.fn.slides.option = {
        preload: false,
        container: "slides_container",
        generateNextPrev: false,
        next: "next",
        prev: "prev",
        pagination: true,
        generatePagination: true,
        prependPagination: false,
        paginationClass: "pagination",
        Newpage: null,
        currentClass: "current",
        fadeSpeed: 350,
        fadeEasing: "",
        slideSpeed: 350,
        slideEasing: "",
        start: 1,
        effect: "slide",
        crossfade: false,
        randomize: false,
        play: 0,
        pause: 0,
        hoverPause: false,
        autoHeight: false,
        autoHeightSpeed: 350,
        bigTarget: false,
        animationStart: function() {},
        animationComplete: function() {},
        slidesLoaded: function() {}
    };
    $.fn.randomize = function(callback) {
        function randomizeOrder() {
            return (Math.round(Math.random()) - 0.5)
        }
        return ($(this).each(function() {
            var $this = $(this);
            var $children = $this.children();
            var childCount = $children.length;
            if (childCount > 1) {
                $children.hide();
                var indices = [];
                for (i = 0; i < childCount; i++) {
                    indices[indices.length] = i
                }
                indices = indices.sort(randomizeOrder);
                $.each(indices, function(j, k) {
                    var $child = $children.eq(k);
                    var $clone = $child.clone(true);
                    $clone.show().appendTo($this);
                    if (callback !== undefined) {
                        callback($child, $clone)
                    }
                    $child.remove()
                })
            }
        }))
    }
})(jQuery);
var CONST = {
    HTMLOBJ: {
        IFRAME: "iframe",
        FORM: "form"
    },
    COMM_TYPE: {
        AJAX: "AJAX",
        IFRAME: "IFRAME",
        FILE: "FILE",
        COMET: "COMET",
        JSONP: "JSONP"
    },
    SERVER_TYPE: {
        CONTACT: "contact",
        MESSAGE: "webapi",
        FILE: "file"
    },
    SERVER_ORDER: {
        PRIMARY: "primary",
        SECONDARY: "secondary",
        NOT_AVAILABLE: "notavailable"
    },
    SORT: {
        ASCENDING: 1,
        DESCENDING: -1
    },
    SERVER_CHECK: {
        PRELOAD: "PRELOAD",
        DYNAMIC: "DYNAMIC"
    },
    CHAT_TYPE: {
        SINGLE: 0,
        GROUP: 1,
        BROADCAST: 3,
        BLANK: -1
    },
    MSG_TYPE: {
        TEXT: 0,
        MEDIA: 1
    }
};
var GLOBAL_CONF = {
    STANDARD_VIDEO_FILE_SIZE: (10 * 1024 * 1024),
    STANDARD_VIDEO_FILE_SIZE_STRING: 10,
    MAX_FILE_COUNT: 10,
    MAX_FILE_SIZE: "10mb",
    FORWARDSTORED_REPLY_LIMIT: 5,
    CHATLIST_BUDDYNAME_VIEW_LIMIT: 50,
    BUDDYLIST_BUDDYNAME_VIEW_LIMIT: 50,
    CHATBUDDYLIST_BUDDYNAME_VIEW_LIMIT: 50,
    MAX_FAVORITESLIST_MAXCOUNT: 50,
    SAVA_MESSAGE_HISTORY_COUNT: 30,
    HOME_CHATS_COUNT: 9,
    HOME_CHATS_VIEW_COUNT: 3,
    POSTON_DEF_NO: 50,
    POSTON_INC_NO: 51,
    POSTON_COMMENT_DEF_NO: 20,
    POSTON_COMMENT_INC_NO: 21,
    GROUP_INC_NO: 30,
    SELETE_UI_COUNT: 10,
    GROUPPROFILE_MEM_COUNT: 20,
    CHATLIST_COUNT: 20,
    CHATLIST_GET_COUNT: 500,
    CHATLIST_GET_LIMIT: 40,
    CHATLIST_MULTI_CHATCLOSE: 20,
    CHAT_MAX_MESSAGE_LENGTH: 10000,
    CHAT_MIXED_MAX_MESSAGE_LENGTH: 1000,
    MAX_CHAT_WINDOW: 20,
    CHATLIST_OVERUSER_NUMBER: 300,
    MAX_BROADCAST_MEMBER: 299,
    MAX_CHAT_MEMBER: 299,
    MAX_SELECTBUDDY_MEMBER: 299,
    LIMIT_CHAT_LIST: 5000,
    MAX_BLOCK_MEMBER: 50,
    BUDDY_SAY_DEF_NO: 10,
    BUDDY_SAY_DEF_CALL_NO: 11,
    BUDDY_SAY_INC_NO: 50,
    BUDDY_SAY_INC_CALL_NO: 51,
    TRUNK_COMMENT_DEF_NO: 20,
    TRUNK_COMMENT_INC_NO: 30,
    SUGGEST_BUDDY_DEF_NO: 51,
    SUGGEST_BUDDY_INC_NO: 50,
    TRUNK_LIST_DEF_NO: 49,
    MY_TRUNK_LIST_DEF_NO: 49,
    HOME_MY_TRUNK_LIST_DEF_NO: 8,
    HOME_MY_TRUNK_LIST_VIEW_COUNT: 7,
    TRUNK_LIST_INC_NO: 12,
    TRUNK_LIST_THUMB_SIZE: 100,
    TRUNK_VIEW_THUM_DEF_NO: 5,
    CHAT_LOG_DEF_NO: 15,
    CHAT_LOG_INC_NO: 50,
    MAX_NICKNAME_LEN: 30,
    MAX_STATUS_LEN: 40,
    MAX_BUDDYSAY_LEN: 140,
    MAX_TRUNK_COMMENT_LEN: 140,
    MAX_CHATMSG_LEN: 1000,
    FAVORITES_REG_EXCEEDS: 50,
    WEB_ACCESS_USER: 0,
    DEVICE_TYPE: "web",
    MOBILE_ACCESS_USER: 1,
    MODE: {
        CRATE: "create",
        VIEW: "view",
        REMOVE: "remove"
    },
    NCOMSIGNOUTURL: window.location.protocol + "//web.archive.org/web/20141125212332/https://pub.content.samsung.com/static/ncomui/common/signout.html",
    NCOMSIGNOUTURL_CN: window.location.protocol + "//web.archive.org/web/20141125212332/https://pub.content.samsung.cn/static/ncomui/common/signout.html",
    SUPPORT_CHAT_TYPE: {
        0: true,
        1: true,
        2: true,
        3: true
    },
    SUPPORT_MESSAGE_TYPE: {
        0: true,
        1: true,
        2: true,
        3: true,
        6: true
    },
    PUSH_MESSAGE_TYPE: "live_recommend",
    CHATROOM_MAXCOUNT: 5000
};
var WEB_ERROR = {
    SUCCESS: 1000,
    SUCCESS_RECEIVER_ERROR: 1001,
    SUCCESS_USER_ERROR: 1002,
    CONNECTION_ERROR_GENERAL: 2001,
    CONNECTION_ID_EXIST: 2002,
    CONNECTION_ID_NOT_EXIST: 2003,
    CONNECTION_NOT_EXTABLISHED: 2004,
    CONNECTION_CLOSED: 2005,
    TOO_MANY_CONNECTION_OPEN: 2006,
    SESSION_ERROR_GENERAL: 3001,
    SESSION_ID_EXIST: 3002,
    SESSION_IS_FULL: 3004,
    SESSION_USER_EXIST: 3006,
    SESSION_USER_NOT_EXIST: 3006,
    SESSION_CLOSED: 3007,
    TOO_MANY_SESSION_OPEN: 3008,
    SESSION_DUPLICATE_REG_USER_EXIST: 3009,
    AUTH_ERROR_GENERAL: 4001,
    AUTH_INVALID_USER: 4002,
    AUTH_CIPHER_KEY_NOT_EXIST: 4003,
    AUTH_CIPHER_KEY_IS_WRONG: 4004,
    AUTH_NOT_REG_USER: 4005,
    MESSAGE_ERROR_GENERAL: 5001,
    MESSAGE_CORRUPT_HEADER: 5002,
    MESSAGE_CORRUPT_BODY: 5003,
    MESSAGE_UNSUPPORT_TYPE: 5004,
    MESSAGE_WRONG_PARAM: 5005,
    MESSAGE_WRONG_CHATTYPE: 5006,
    MESSAGE_WRONG_SESSIONID: 5007,
    MESSAGE_INVITEUSER_NOT_EXIST: 5008,
    MESSAGE_BLOCK_RECEIVER: 5009,
    MESSAGE_OVER_LIMIT_MESSAGE_LENGTH: 5010,
    MESSAGE_FAILED: 5011,
    DB_ERROR_GENERAL: 6001,
    DB_INVALID_RECEIVER: 6002,
    DB_ERROR_INSERT_MESSAGE: 6003,
    DB_ERROR_SELECT_REG_UID: 6004,
    DB_ERROR_SELECT_REGINFO: 6005,
    DB_ERROR_SELECT_BLOCKLIST: 6006,
    DB_ERROR_SELECT_INBOX: 6007,
    DB_ERROR_DELETE_INBOX: 6008,
    DB_ERROR_DELETE_ALL_INBOX: 6009,
    DB_ERROR_SELECT_DEVICEINFO: 6010,
    DB_ERROR_SELECT_DEVICELIST: 6011,
    APISERVER_ERROR_GENERAL: 7001,
    AUTH_INVALID_COOKIE: 7002,
    COOKIE_EXPIRED: 7003,
    COOKIE_NOT_EXIST: 7004,
    MANDATORY_VALUE_ERROR: 7005,
    CONTACT_REG_ERROR: 7006,
    CONTACT_DEREG_ERROR: 7007,
    CONTENT_TYPE_ERROR: 7008,
    CONTACT_CONN_ERROR: 7009,
    ANOTHER_PUSH_CONNECTION: 8001,
    PUSH_IDLE_TIMEOUT: 8002,
    PUSH_ERROR_GENERAL: 8003,
    DUPLICATE_PUSH_CONNECTION: 8004,
    getErrorNameByCode: function(resultCode) {
        for (var name in ERROR) {
            if (ERROR[name] == resultCode) {
                return name
            }
        }
    },
    getErrorCodeByName: function(name) {
        return ERROR[name]
    }
};
var ACTION_TYPE = {
    SET: "set",
    DELETE: "del"
};
var ERROR_TYPE = {
    ignore: "ignore",
    logout: "logout",
    internal: "internal"
};
var WEB_ERROR = {
    "1000": {
        message: "SUCCESS",
        type: ""
    },
    "1001": {
        message: "SUCCESS_RECEIVER_ERROR",
        type: ""
    },
    "1002": {
        message: "SUCCESS_USER_ERROR",
        type: ""
    },
    "2001": {
        message: "CONNECTION_ERROR_GENERAL",
        type: ""
    },
    "2002": {
        message: "CONNECTION_ID_EXIST",
        type: ""
    },
    "2003": {
        message: "CONNECTION_ID_NOT_EXIST",
        type: ""
    },
    "2004": {
        message: "CONNECTION_NOT_EXTABLISHED",
        type: ""
    },
    "2005": {
        message: "CONNECTION_CLOSED",
        type: ""
    },
    "2006": {
        message: "TOO_MANY_CONNECTION_OPEN",
        type: ""
    },
    "3001": {
        message: "SESSION_ERROR_GENERAL",
        type: ""
    },
    "3002": {
        message: "SESSION_ID_EXIST",
        type: ""
    },
    "3004": {
        message: "SESSION_IS_FULL",
        type: ""
    },
    "3006": {
        message: "SESSION_USER_EXIST",
        type: ""
    },
    "3006": {
        message: "SESSION_USER_NOT_EXIST",
        type: ""
    },
    "3007": {
        message: "SESSION_CLOSED",
        type: ""
    },
    "3008": {
        message: "TOO_MANY_SESSION_OPEN",
        type: ""
    },
    "3009": {
        message: "SESSION_DUPLICATE_REG_USER_EXIST",
        type: ""
    },
    "4001": {
        message: "AUTH_ERROR_GENERAL",
        type: ""
    },
    "4002": {
        message: "AUTH_INVALID_USER",
        type: ""
    },
    "4003": {
        message: "AUTH_CIPHER_KEY_NOT_EXIST",
        type: ""
    },
    "4004": {
        message: "AUTH_CIPHER_KEY_IS_WRONG",
        type: ""
    },
    "4005": {
        message: "AUTH_NOT_REG_USER",
        type: ""
    },
    "5001": {
        message: "MESSAGE_ERROR_GENERAL",
        type: ""
    },
    "5002": {
        message: "MESSAGE_CORRUPT_HEADER",
        type: ""
    },
    "5003": {
        message: "MESSAGE_CORRUPT_BODY",
        type: ""
    },
    "5004": {
        message: "MESSAGE_UNSUPPORT_TYPE",
        type: ""
    },
    "5005": {
        message: "MESSAGE_WRONG_PARAM",
        type: ""
    },
    "5006": {
        message: "MESSAGE_WRONG_CHATTYPE",
        type: ""
    },
    "5007": {
        message: "MESSAGE_WRONG_SESSIONID",
        type: ""
    },
    "5008": {
        message: "MESSAGE_INVITEUSER_NOT_EXIST",
        type: ""
    },
    "5009": {
        message: "MESSAGE_BLOCK_RECEIVER",
        type: ""
    },
    "5010": {
        message: "MESSAGE_OVER_LIMIT_MESSAGE_LENGTH",
        type: ""
    },
    "5011": {
        message: "MESSAGE_FAILED",
        type: ""
    },
    "6001": {
        message: "DB_ERROR_GENERAL",
        type: ""
    },
    "6002": {
        message: "DB_INVALID_RECEIVER",
        type: ""
    },
    "6003": {
        message: "DB_ERROR_INSERT_MESSAGE",
        type: ""
    },
    "6004": {
        message: "DB_ERROR_SELECT_REG_UID",
        type: ""
    },
    "6005": {
        message: "DB_ERROR_SELECT_REGINFO",
        type: ""
    },
    "6006": {
        message: "DB_ERROR_SELECT_BLOCKLIST",
        type: ""
    },
    "6007": {
        message: "DB_ERROR_SELECT_INBOX",
        type: ""
    },
    "6008": {
        message: "DB_ERROR_DELETE_INBOX",
        type: ""
    },
    "6009": {
        message: "DB_ERROR_DELETE_ALL_INBOX",
        type: ""
    },
    "6010": {
        message: "DB_ERROR_SELECT_DEVICEINFO",
        type: ""
    },
    "6011": {
        message: "DB_ERROR_SELECT_DEVICELIST",
        type: ""
    },
    "7001": {
        message: "APISERVER_ERROR_GENERAL",
        type: ""
    },
    "7002": {
        message: "AUTH_INVALID_COOKIE",
        type: ""
    },
    "7003": {
        message: "COOKIE_EXPIRED",
        type: ""
    },
    "7004": {
        message: "COOKIE_NOT_EXIST",
        type: ""
    },
    "7005": {
        message: "MANDATORY_VALUE_ERROR",
        type: ""
    },
    "7006": {
        message: "CONTACT_REG_ERROR",
        type: ""
    },
    "7007": {
        message: "CONTACT_DEREG_ERROR",
        type: ""
    },
    "7008": {
        message: "CONTENT_TYPE_ERROR",
        type: ""
    },
    "7009": {
        message: "CONTACT_CONN_ERROR",
        type: ""
    },
    "8001": {
        message: "ANOTHER_PUSH_CONNECTION",
        type: ""
    },
    "8002": {
        message: "PUSH_IDLE_TIMEOUT",
        type: ""
    },
    "8003": {
        message: "PUSH_ERROR_GENERAL",
        type: ""
    }
};
var CONTACT_ERROR_CODE = {
    "400": {
        "CCS-00001": {
            message: "{argument1} is mandatory",
            type: ""
        },
        "CCS-00002": {
            message: "uid[{argument1}] is max 36 letter string",
            type: ""
        },
        "CCS-00003": {
            message: "imei[{argument1}] is not 14~16 length alphabet or digits exception",
            type: ""
        }
    },
    "401": {
        "CCS-00011": {
            message: "Authentication failed. Not registered user",
            type: ""
        },
        "CCS-00012": {
            message: "Authentication failed. Invalid user",
            type: ""
        }
    },
    "404": {
        "CCS-00404": {
            message: "Page Not Found",
            type: ""
        }
    },
    "500": {
        "CCS-00900": {
            message: "Internal server error",
            type: ""
        },
        "CCS-00911": {
            message: "Please make GetVersion Request First",
            type: ""
        },
        "CCS-00912": {
            message: "AES Decoding Fail, Please check Key",
            type: ""
        }
    }
};
var FILE_ERROR_CODE = {
    "400": {
        "CFS-00001": {
            message: "{argument1} is mandatory",
            type: ""
        },
        "CFS-00002": {
            message: "uid[{argument1}] is max 36 letter string",
            type: ""
        },
        "CFS-00003": {
            message: "imei[{argument1}] is not 14~16 length alphabet or digits exception",
            type: ""
        },
        "CFS-00004": {
            message: "filename is not valid (max 64-letter string)",
            type: ""
        }
    },
    "401": {
        "CFS-00011": {
            message: "Authentication failed. Not registered user",
            type: ""
        },
        "CFS-00012": {
            message: "Authentication failed. Invalid user",
            type: ""
        }
    },
    "404": {
        "CFS-00404": {
            message: "Page Not Found",
            type: ""
        }
    },
    "500": {
        "CFS-00900": {
            message: "Internal server error",
            type: ""
        },
        "CFS-00911": {
            message: "Please make GetVersion Request First",
            type: ""
        },
        "CFS-00912": {
            message: "AES Decoding Fail, Please check Key",
            type: ""
        }
    }
};
var MONTHS_CHAR = {
    Jan: "01",
    Feb: "02",
    Mar: "03",
    Apr: "04",
    May: "05",
    Jun: "06",
    Jul: "07",
    Aug: "08",
    Sep: "09",
    Oct: "10",
    Nov: "11",
    Dec: "12"
};
var MONTHS_NUM = {
    "01": "Jan",
    "02": "Feb",
    "03": "Mar",
    "04": "Apr",
    "05": "May",
    "06": "Jun",
    "07": "Jul",
    "08": "Aug",
    "09": "Sep",
    "10": "Oct",
    "11": "Nov",
    "12": "Dec"
};
var MONTHS_ARR = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
var MONTHS_CHAR_ORG = {
    January: "01",
    February: "02",
    March: "03",
    April: "04",
    May: "05",
    June: "06",
    July: "07",
    August: "08",
    September: "09",
    October: "10",
    November: "11",
    December: "12"
};
var MONTHS_NUM_ORG = {
    "01": "January",
    "02": "February",
    "03": "March",
    "04": "April",
    "05": "May",
    "06": "June",
    "07": "July",
    "08": "August",
    "09": "September",
    "10": "October",
    "11": "November",
    "12": "December"
};
var MONTHS_ARR_ORG = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
var NO_GROUP = "favorites";
var WINDOW_MODE = {
    CREATE: "create",
    VIEW: "view",
    REMOVE: "remove",
    EDIT: "edit"
};
var WINDOW_TYPE = {
    GROUPPROFILE: "groupprofile",
    GROUPPROFILEIMAGE: "groupprofileimage",
    CHAT: "chat",
    STARTCHAT: "startchat",
    CHATINFO: "chatinfo",
    STARTGROUP: "startgroup",
    SAVEBUDDY: "savebuddy",
    SUGGESTBUDDY: "suggestbuddy",
    HIDDEN: "hidden",
    BLOCK: "block",
    ADDBLOCK: "addblock",
    POSTBLOCK: "postblock",
    MYTRUNKDETAIL: "mytrunkdetail",
    TRUNKIMAGEVIEW: "trunkimageview"
};
var BUDDY_SAVE_TYPE = {
    VCF: "VCF",
    CSV: "CSV",
    EXCEL: "EXCEL"
};
var HOME_NOTI_TYPE = {
    NEW: "NEW",
    BIRTH: "BIRTH"
};
var SHOW_HISTORY = {
    TRUE: "TRUE",
    NULL: "NULL",
    FALSE: "FALSE"
};