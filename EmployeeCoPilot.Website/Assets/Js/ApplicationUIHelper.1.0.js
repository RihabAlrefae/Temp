function showControl(control) {
    var element = document.getElementById(control);
    if (element != null)
        element.style.display = "block";
}

function hideControl(control) {
    var element = document.getElementById(control);
    if (element != null)
        element.style.display = "none";
}

function disableControl(control) {
    var element = document.getElementById(control);

    if (element != null) {

        if (element.attributes["disabled"] != null) {
            element.removeAttribute("disabled");
        }

        element.setAttribute("disabled", "true");
    }
}

function enableControl(control) {
    var element = document.getElementById(control);

    if (element != null) {

        if (element.attributes["disabled"] != null) {
            element.removeAttribute("disabled");
        }
    }
}


