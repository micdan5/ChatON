var _cLogin = {
    removeParam_Modeblock: function(sendUrl) {
        sendUrl = sendUrl.replace(/(\?|\&)+modeblock=[^&]*/gi, "");
        sendUrl = sendUrl.replace(/\?|\&/, "?");
        return sendUrl
    },
    getAccountFormInfo: function() {
        var signinForm = $('form[name$="signin"]');
        var elLgnID = $('input[name$="svcIptLgnID"]', signinForm);
        var elLgnPD = $('input[name$="svcIptLgnPD"]', signinForm);
        var sgstLgnID = elLgnID.attr("placeholder");
        var queryString = ("" != window.location.search.substring(1)) ? "?" + window.location.search.substring(1) : "";
        var returnURL = "/index.html" + queryString;
        var signUpURL = "/account/register.html" + queryString;
        var registURL = "/account/signin.html" + queryString;
        returnURL = _cLogin.removeParam_Modeblock(returnURL);
        signUpURL = _cLogin.removeParam_Modeblock(signUpURL);
        signUpURL = _cLogin.removeParam_Modeblock(signUpURL);
        $("<input>").attr({
            type: "hidden",
            name: "actionID",
            value: "StartAP"
        }).appendTo(signinForm);
        $("<input>").attr({
            type: "hidden",
            name: "registURL",
            value: chatonUrl + returnURL
        }).appendTo(signinForm);
        $("<input>").attr({
            type: "hidden",
            name: "returnURL",
            value: chatonUrl + returnURL
        }).appendTo(signinForm);
        $("<input>").attr({
            type: "hidden",
            name: "goBackURL",
            value: chatonUrl + returnURL
        }).appendTo(signinForm);
        signinForm.submit(function(frm) {});
        elLgnID.focus(function() {
            if ($(this).val() == sgstLgnID) {
                $(this).val("")
            }
        });
        elLgnID.blur(function() {
            if ($(this).val() == "") {
                $(this).val(sgstLgnID)
            }
        });
        if ($.cookie("check_save_email") != null && $.cookie("check_save_email") != sgstLgnID) {
            elLgnID.val($.cookie("check_save_email"));
            $('input[name$="check_save_email"]').attr("checked", true);
            setTimeout(function() {
                elLgnPD.focus()
            }, 1000)
        } else {
            setTimeout(function() {
                elLgnID.focus()
            }, 1000)
        }
        var findpasswdForm = $('form[name$="findpasswd"]');
        $("<input>").attr({
            type: "hidden",
            name: "actionID",
            value: "FindPassword"
        }).appendTo(findpasswdForm);
        $("<input>").attr({
            type: "hidden",
            name: "returnURL",
            value: chatonUrl + returnURL
        }).appendTo(findpasswdForm);
        $("<input>").attr({
            type: "hidden",
            name: "goBackURL",
            value: chatonUrl + returnURL
        }).appendTo(findpasswdForm);
        findpasswdForm.submit(function(frm) {
            return true
        });
        var signupForm = $('form[name$="signup"]');
        $("<input>").attr({
            type: "hidden",
            name: "actionID",
            value: "SignupAP"
        }).appendTo(signupForm);
        $("<input>").attr({
            type: "hidden",
            name: "signUpURL",
            value: chatonUrl + signUpURL
        }).appendTo(signupForm);
        $("<input>").attr({
            type: "hidden",
            name: "registURL",
            value: chatonUrl + registURL
        }).appendTo(signupForm);
        $("<input>").attr({
            type: "hidden",
            name: "returnURL",
            value: chatonUrl + returnURL
        }).appendTo(signupForm);
        $("<input>").attr({
            type: "hidden",
            name: "goBackURL",
            value: chatonUrl + returnURL
        }).appendTo(signupForm);
        signupForm.submit(function(frm) {
            return true
        })
    },
    loginBoxEvent: function() {
        $(".loginBox .textField .inputTextArea").live("focus", function() {
            $(this).addClass("inputTextAreaFocus")
        });
        $(".loginBox .textField .inputTextArea").live("blur", function() {
            $(this).removeClass("inputTextAreaFocus")
        });
        var CheckTimer = null;
        var CheckTimer2 = null;
        $("#emailDefault").on("click", function() {
            $("#svcIptLgnID").focus()
        });
        $("#svcIptLgnID").on("keypress focus focusin mousedown keyup cut paste keydown change focusout", function(e) {
            var oTarget = $(this);
            if (e.type == "focus") {
                if ($.trim($(this).val()) == "") {
                    oTarget.val("")
                }
            } else {
                clearInterval(CheckTimer);
                CheckTimer = null;
                CheckTimer = setInterval(function(e) {
                    if (oTarget.val() != "") {
                        $("#emailDefault").hide()
                    } else {
                        $("#emailDefault").show()
                    }
                }, 50)
            }
        }).on("blur", function() {
            clearInterval(CheckTimer);
            CheckTimer = null;
            var thisVal = $(this).val();
            if (thisVal == "" || thisVal == null) {
                $("#emailDefault").show()
            }
            if (thisVal != "") {
                if (Lcode == "CN" || Lcode == "IN") {
                    var idTYpe = /^[0-9+]{4,20}$/;
                    if (idTYpe.test(thisVal)) {
                        $("#idpwConfirm").hide()
                    } else {
                        if (thisVal.indexOf("@") < 0 || thisVal.indexOf(".") < 0) {
                            $("#idpwConfirm").show();
                            $("#svcIptLgnID").focus();
                            $("#svcIptLgnID").val(thisVal.replace(/\s/g, ""));
                            setTimeout(function() {
                                $("#svcIptLgnPD").blur().removeClass("inputTextAreaFocus")
                            }, 100)
                        } else {
                            $("#idpwConfirm").hide()
                        }
                    }
                } else {
                    if (thisVal.indexOf("@") < 0 || thisVal.indexOf(".") < 0) {
                        $("#idpwConfirm").show();
                        $("#svcIptLgnID").focus();
                        $("#svcIptLgnID").val(thisVal.replace(/\s/g, ""));
                        setTimeout(function() {
                            $("#svcIptLgnPD").blur().removeClass("inputTextAreaFocus")
                        }, 100)
                    } else {
                        $("#idpwConfirm").hide()
                    }
                }
            } else {
                $("#idpwConfirm").hide()
            }
        });
        $("#PassDefault").on("click", function() {
            $("#svcIptLgnPD").focus()
        });
        $("#svcIptLgnPD").on("focus keypress focusin mousedown paste change keydown change", function(e) {
            e = e || window.event;
            var pTarget = $(this);
            if (e.type == "focus") {
                if ($.trim($(this).val()) == "") {
                    pTarget.val("")
                }
            } else {
                if (e.type == "keypress" || e.type == "focusin" || e.type == "mousedown" || e.type == "paste" || e.type == "change") {
                    if ($("#svcIptLgnID").val() != "") {
                        if (Lcode == "CN" || Lcode == "IN") {
                            var idTYpe = /^[0-9+]{4,20}$/;
                            if (idTYpe.test($("#svcIptLgnID").val())) {
                                $("#idpwConfirm").hide()
                            } else {
                                if ($("#svcIptLgnID").val().indexOf("@") < 0 || $("#svcIptLgnID").val().indexOf(".") < 0) {
                                    $("#idpwConfirm").show();
                                    $("#svcIptLgnID").val($("#svcIptLgnID").val().replace(/\s/g, ""));
                                    setTimeout(function() {
                                        $("#svcIptLgnPD").blur().removeClass("inputTextAreaFocus");
                                        $("#svcIptLgnID").focus()
                                    }, 100)
                                }
                            }
                        } else {
                            if ($("#svcIptLgnID").val().indexOf("@") < 0 || $("#svcIptLgnID").val().indexOf(".") < 0) {
                                $("#idpwConfirm").show();
                                $("#svcIptLgnID").val($("#svcIptLgnID").val().replace(/\s/g, ""));
                                setTimeout(function() {
                                    $("#svcIptLgnPD").blur().removeClass("inputTextAreaFocus");
                                    $("#svcIptLgnID").focus()
                                }, 100)
                            }
                        }
                    }
                    clearInterval(CheckTimer2);
                    CheckTimer2 = null;
                    CheckTimer2 = setInterval(function(e) {
                        if (pTarget.val() != "") {
                            $("#PassDefault").hide()
                        } else {
                            $("#PassDefault").show()
                        }
                    }, 50)
                }
            }
        }).on("blur", function() {
            clearInterval(CheckTimer2);
            CheckTimer2 = null;
            if ($(this).val() == "" || $(this).val() == null) {
                $("#PassDefault").show()
            }
        }).on("keydown", function(e) {
            if (e.keyCode == 13) {
                signinsubmit()
            }
        });
        if ($.cookie("check_save_email") != null) {
            $("#svcIptLgnID").val($.cookie("check_save_email"));
            $("#emailDefault").hide();
            $('input[name$="check_save_email"]').attr("checked", true);
            setTimeout(function() {
                $("#svcIptLgnPD").focus()
            }, 1000)
        } else {
            setTimeout(function() {
                $("#svcIptLgnID").focus()
            }, 1000)
        }
    },
    movetosignin: function() {
        var isuseCookie = true;
        var cookieName = "testCookie" + (new Date().getTime());
        document.cookie = cookieName + "=cookieValue";
        var cookiesEnabled = document.cookie.indexOf(cookieName) != -1;
        if (cookiesEnabled) {
            isuseCookie = true;
            $.cookie(cookieName, null)
        } else {
            isuseCookie = false
        }
        if (isuseCookie) {
            var obj = document.getElementById("signin");
            obj.submit()
        } else {
            alert(DATA.langString("browser.cookie.notuse"))
        }
    },
    accountmodify: function() {
        var form = $('form[name$="accountmodify"]');
        $("<input>").attr({
            type: "hidden",
            name: "actionID",
            value: "ModifyUserInfo"
        }).appendTo(form);
        $("<input>").attr({
            type: "hidden",
            name: "GUID",
            value: accountGuid
        }).appendTo(form);
        form.submit()
    },
    memberLogout: function() {
        if (typeof(_wm) != "undefined") {
            var aPopoutWindowList = DATA.popoutWindowList.getItems();
            var _this = this;
            if (aPopoutWindowList != null) {
                _wm.createAlert(DATA.langString("login.btn.logout"), DATA.langString("chat.closeallpopout"), DATA.langString("btn.ok"), DATA.langString("btn.cancel"), function() {
                    for (var i = 0, iaPopoutWindowList = aPopoutWindowList.length; i < iaPopoutWindowList; i++) {
                        aPopoutWindowList[i].close()
                    }
                    _this.logoutProcess(true)
                }, function() {
                    return false
                })
            } else {
                _this.logoutProcess(true)
            }
        } else {
            this.logoutProcess(true)
        }
    },
    logoutProcess: function(isMember) {
        if (CHATON_HEADER.beta) {
            var _url = GLOBAL_CONF.NCOMSIGNOUTURL;
            if ("CN" == getCookie("_common_country")) {
                _url = GLOBAL_CONF.NCOMSIGNOUTURL_CN
            }
            var params = ("" != window.location.search.substring(1)) ? "?" + window.location.search.substring(1) : "";
            params = params.replace(/(\?|\&)+hmenu=[^&]*/gi, "").replace(/(\?|\&)+smenu=[^&]*/gi, "").replace(/(\?|\&)+sid=[^&]*/gi, "").replace(/(\?|\&)+bid=[^&]*/gi, "");
            params = params.replace(/\?|\&/, "?");
            document.location.href = _url + "?returnUrl=" + $("#signout").attr("action") + encodeURIComponent(params)
        } else {
            $("#signout").submit()
        }
    }
};
}