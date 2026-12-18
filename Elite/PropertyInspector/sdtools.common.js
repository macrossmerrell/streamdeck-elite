// sdtools.common.js v0.8
var websocket = null,
    uuid = null,
    registerEventName = null,
    actionInfo = {},
    inInfo = {},
    runningApps = [],
    isQT = navigator.appVersion.includes('QtWebEngine');

function connectElgatoStreamDeckSocket(inPort, inUUID, inRegisterEvent, inInfo, inActionInfo) {
    uuid = inUUID;
    registerEventName = inRegisterEvent;
    console.log(inUUID, inActionInfo);
    actionInfo = JSON.parse(inActionInfo); // cache the info
    inInfo = JSON.parse(inInfo);
    websocket = new WebSocket('ws://localhost:' + inPort);

    addDynamicStyles(inInfo.colors);

    websocket.onopen = websocketOnOpen;
    websocket.onmessage = websocketOnMessage;

    // Allow others to get notified that the websocket is created
    var event = new Event('websocketCreate');
    document.dispatchEvent(event);

    loadConfiguration(actionInfo.payload.settings);
}

function websocketOnOpen() {
    var json = {
        event: registerEventName,
        uuid: uuid
    };
    websocket.send(JSON.stringify(json));

    // Notify the plugin that we are connected
    sendValueToPlugin('propertyInspectorConnected', 'property_inspector');
}

function websocketOnMessage(evt) {
    // Received message from Stream Deck
    var jsonObj = JSON.parse(evt.data);

    if (jsonObj.event === 'sendToPropertyInspector') {
        var payload = jsonObj.payload;
        loadConfiguration(payload);
    }
    else if (jsonObj.event === 'didReceiveSettings') {
        var payload = jsonObj.payload;
        loadConfiguration(payload.settings);
    }
    else {
        console.log("Unhandled websocketOnMessage: " + jsonObj.event);
    }
}

function loadConfiguration(payload) {
    console.log('loadConfiguration');
    console.log(payload);
    for (var key in payload) {
        try {
            var elem = document.getElementById(key);
            if (elem.classList.contains("sdCheckbox")) { // Checkbox
                elem.checked = payload[key];
            }
            else if (elem.classList.contains("sdFile")) { // File
                var elemFile = document.getElementById(elem.id + "Filename");
                elemFile.innerText = payload[key];
                if (!elemFile.innerText) {
                    elemFile.innerText = "No file...";
                }
                updateFilePreview(key, payload[key]);
            }
            else { // Normal value
                elem.value = payload[key];
            }
            console.log("Load: " + key + "=" + payload[key]);
        }
        catch (err) {
            console.log("loadConfiguration failed for key: " + key + " - " + err);
        }
    }
}

function clearFileName(id) {
    var payload = {};
    var elements = document.getElementsByClassName("sdProperty");

    Array.prototype.forEach.call(elements, function (elem) {
        var key = elem.id;
        if (elem.classList.contains("sdCheckbox")) { // Checkbox
            payload[key] = elem.checked;
        }
        else if (elem.classList.contains("sdFile")) { // File
            var elemFile = document.getElementById(elem.id + "Filename");
            payload[key] = elem.value;
            if (!elem.value) {
                // Fetch innerText if file is empty (happens when we lose and regain focus to this key)
                payload[key] = elemFile.innerText;
            }
            else {
                // Set value on initial file selection
                elemFile.innerText = elem.value;
            }
        }
        else { // Normal value
            payload[key] = elem.value;
        }

        if (key == id)
        {
          elem.value = null;
          payload[key] = null;
          var elemFile = document.getElementById(id + "Filename");
          elemFile.innerText = null;
          updateFilePreview(id, null);
        }

        console.log("Save: " + key + "<=" + payload[key]);
    });
    setSettingsToPlugin(payload);
}

function setSettings() {
    var payload = {};
    var elements = document.getElementsByClassName("sdProperty");

    Array.prototype.forEach.call(elements, function (elem) {
        var key = elem.id;
        if (elem.classList.contains("sdCheckbox")) { // Checkbox
            payload[key] = elem.checked;
        }
        else if (elem.classList.contains("sdFile")) { // File
            var elemFile = document.getElementById(elem.id + "Filename");
            payload[key] = elem.value;
            if (!elem.value) {
                // Fetch innerText if file is empty (happens when we lose and regain focus to this key)
                payload[key] = elemFile.innerText;
            }
            else {
                // Set value on initial file selection
                elemFile.innerText = elem.value;
            }
            updateFilePreview(key, payload[key]);
        }
        else { // Normal value
            payload[key] = elem.value;
        }
        console.log("Save: " + key + "<=" + payload[key]);
    });
    setSettingsToPlugin(payload);
}

function setSettingsToPlugin(payload) {
    if (websocket && (websocket.readyState === 1)) {
        const json = {
            'event': 'setSettings',
            'context': uuid,
            'payload': payload
        };
        websocket.send(JSON.stringify(json));
        var event = new Event('settingsUpdated');
        document.dispatchEvent(event);
    }
}

// our method to pass values to the plugin
function sendValueToPlugin(value, param) {
    if (websocket && (websocket.readyState === 1)) {
        const json = {
            'action': actionInfo['action'],
            'event': 'sendToPlugin',
            'context': uuid,
            'payload': {
                [param]: value
            }
        };
        websocket.send(JSON.stringify(json));
    }
}

function openWebsite() {
    if (websocket && (websocket.readyState === 1)) {
        const json = {
            'event': 'openUrl',
            'payload': {
                'url': 'https://mhwlng.github.io'
            }
        };
        websocket.send(JSON.stringify(json));
    }
}

if (!isQT) {
    document.addEventListener('DOMContentLoaded', function () {
        initPropertyInspector();
    });
}

document.addEventListener('DOMContentLoaded', function () {
    promoteCommentSections();
    normalizeGroupCards();
    colorizeGroupCards();
    subdivideCardFields();
    addClearFileLinks();
});

/* The only way to unset a chosen file is clicking its label (onclick="clearFileName(...)"),
   and nothing on the label itself says so - it reads as plain, non-interactive text otherwise.
   Inject a small, always-visible "Clear" link next to the file picker instead of hand-adding
   one to every one of these across every button's Property Inspector HTML. */
function addClearFileLinks() {
    var labels = document.querySelectorAll('.sdpi-item-label[onclick]');
    Array.prototype.forEach.call(labels, function (label) {
        var match = /clearFileName\('([^']+)'\)/.exec(label.getAttribute('onclick') || '');
        if (!match) return;

        var fileGroup = label.parentElement.querySelector('.sdpi-item-group.file');
        if (!fileGroup || fileGroup.querySelector('.sdpi-clear-link')) return;

        var id = match[1];
        var clear = document.createElement('span');
        clear.className = 'sdpi-clear-link';
        clear.textContent = 'Clear';
        clear.onclick = function () { clearFileName(id); };
        fileGroup.appendChild(clear);
    });
}

/** GROUP CARD COLOR-CODING (Elite) */
/* Gives every section card its own accent color and a monogram badge, derived
   from the card's own heading text so there is nothing to maintain per button
   or per state - the same heading always lands on the same color. The CSS
   (.sdpi-item[type="group"] and its ::before) reads these as custom
   properties / a data attribute set here. */

var ELITE_CARD_PALETTE = ["#4DA8FF", "#35D0A0", "#FF8A3D", "#B98CFF", "#FF6B9D", "#FFD166", "#5CE1E8", "#8BD17C"];

function eliteHashString(text) {
    var hash = 0;
    for (var i = 0; i < text.length; i++) {
        hash = (hash * 31 + text.charCodeAt(i)) | 0;
    }
    return Math.abs(hash);
}

function eliteHexToRgba(hex, alpha) {
    var r = parseInt(hex.substring(1, 3), 16);
    var g = parseInt(hex.substring(3, 5), 16);
    var b = parseInt(hex.substring(5, 7), 16);
    return "rgba(" + r + ", " + g + ", " + b + ", " + alpha + ")";
}

function colorizeGroupCards() {
    var groups = document.querySelectorAll('.sdpi-item[type="group"]');

    Array.prototype.forEach.call(groups, function (group) {
        var label = group.querySelector(".sdpi-item-label");
        if (!label) return;

        var title = label.textContent.trim();
        if (!title) return;

        var color = ELITE_CARD_PALETTE[eliteHashString(title) % ELITE_CARD_PALETTE.length];

        group.style.setProperty("--card-accent", color);
        group.style.setProperty("--card-tint", eliteHexToRgba(color, 0.07));
        label.setAttribute("data-initial", title.charAt(0).toUpperCase());
    });
}

/** FIELD SUB-CARDS (Elite) */
/* Groups a card's own fields into smaller boxed "sub-cards" (Image, Top Text
   + its color/position/bold, Bottom Text + ..., etc.) instead of one long
   flat list, by comparing each field's own label text - no per-button
   mapping to maintain, since the labels already follow a consistent
   "Top Text", "Top Text Color", "Top Text Position" style naming pattern
   throughout the plugin. Any leading word shared by every field in a card
   (e.g. "Oxygen" on OnFootExploration's per-gas fields) is stripped first so
   grouping is driven by the next distinguishing word instead. */

function eliteFieldLabelWords(item) {
    var label = item.querySelector(":scope > .sdpi-item-label");
    var text = label ? label.textContent.replace(/:\s*$/, "").trim() : "";
    return text.length ? text.split(/\s+/) : [];
}

function subdivideCardFields() {
    var innerGroups = document.querySelectorAll('.sdpi-item[type="group"] > .sdpi-item-group');

    Array.prototype.forEach.call(innerGroups, function (inner) {
        var items = Array.prototype.filter.call(inner.children, function (el) {
            return el.classList.contains("sdpi-item");
        });
        if (items.length < 2) return;

        var wordLists = items.map(eliteFieldLabelWords);

        var commonLen = 0;
        for (var i = 0; i < wordLists[0].length; i++) {
            var word = wordLists[0][i].toLowerCase();
            var sharedByAll = wordLists.every(function (words) {
                return (words[i] || "").toLowerCase() === word;
            });
            if (!sharedByAll) break;
            commonLen++;
        }

        var keys = wordLists.map(function (words) {
            var trimmed = words.length > commonLen ? words.slice(commonLen) : words;
            return (trimmed[0] || "").toLowerCase();
        });

        var i = 0;
        while (i < items.length) {
            var key = keys[i];
            var j = i;
            while (j < items.length && keys[j] === key) j++;

            var subcard = document.createElement("div");
            subcard.className = "sdpi-subcard";
            items[i].parentElement.insertBefore(subcard, items[i]);
            for (var m = i; m < j; m++) {
                subcard.appendChild(items[m]);
            }

            i = j;
        }
    });
}

/** COMMENT-SECTION PROMOTION (Elite) */
/* Several Property Inspector pages (RouteAdv, On Foot Exploration, ...) mark
   their sections with a plain HTML comment - <!-- ===== Oxygen ===== --> -
   followed by that section's fields and a closing <hr>, with no heading
   element at all, so there is nothing for the card CSS to box. This promotes
   each such comment into a real [type="group"] heading (title taken from the
   comment text) and moves that section's fields into it, the same shape
   normalizeGroupCards() already produces for pages that do have a heading.
   Content before the first marker, and after the last section's closing
   <hr>, is left where it is - it isn't part of any section. */
function promoteCommentSections() {
    var wrappers = document.querySelectorAll(".sdpi-wrapper");

    Array.prototype.forEach.call(wrappers, function (wrapper) {
        var walker = document.createTreeWalker(wrapper, NodeFilter.SHOW_COMMENT, null);
        var markers = [];
        var node;
        while ((node = walker.nextNode())) {
            var m = /^\s*=+\s*(.+?)\s*=+\s*$/.exec(node.nodeValue);
            if (m) markers.push({ comment: node, title: m[1] });
        }

        markers.forEach(function (marker) {
            var comment = marker.comment;
            var parent = comment.parentNode;

            var group = document.createElement("div");
            group.setAttribute("type", "group");
            group.className = "sdpi-item";

            var label = document.createElement("div");
            label.className = "sdpi-item-label";
            label.textContent = marker.title;
            group.appendChild(label);

            var inner = document.createElement("div");
            inner.className = "sdpi-item-group";
            group.appendChild(inner);

            parent.insertBefore(group, comment);

            var sibling = comment.nextSibling;
            while (sibling) {
                var next = sibling.nextSibling;

                if (sibling.nodeType === Node.ELEMENT_NODE && sibling.tagName === "HR") {
                    sibling.remove(); // the card border now provides this separation
                    break; // this section's closing boundary
                }
                if (sibling.nodeType === Node.COMMENT_NODE) break; // next marker with no <hr> - stop rather than guess
                if (sibling.nodeType === Node.ELEMENT_NODE && sibling.classList.contains("sdpi-item")) {
                    inner.appendChild(sibling);
                }
                else if (sibling.nodeType === Node.TEXT_NODE && !sibling.textContent.trim()) {
                    sibling.remove(); // tidy stray whitespace left behind
                }

                sibling = next;
            }

            comment.remove();
        });
    });
}

/** GROUP CARD NORMALIZATION (Elite) */
/* Some Property Inspector pages (e.g. OdysseyShipStatus.html) only wrap the
   heading label itself in the [type="group"] div, with that section's actual
   fields following as separate, un-nested siblings - so the card CSS in
   sdpi.css only boxes the heading, leaving the fields flat below it. Others
   (e.g. Alert.html) already nest those fields in their own .sdpi-item-group
   inside the heading div, which the card CSS boxes correctly as one piece.
   This normalizes the first pattern into the second at runtime, so every
   section renders as a single card regardless of which pattern its HTML
   uses, without editing any individual Property Inspector page. */
function normalizeGroupCards() {
    var groups = document.querySelectorAll('.sdpi-item[type="group"]');

    Array.prototype.forEach.call(groups, function (group) {
        // Already has its own nested .sdpi-item-group (not a file-picker's
        // ".sdpi-item-group.file") - this section is already one piece.
        var alreadyNested = Array.prototype.some.call(group.children, function (child) {
            return child.classList.contains("sdpi-item-group") && !child.classList.contains("file");
        });
        if (alreadyNested) return;

        var wrapper = document.createElement("div");
        wrapper.className = "sdpi-item-group";

        var node = group.nextElementSibling;
        while (node) {
            var isBoundary = node.tagName === "HR" ||
                (node.classList.contains("sdpi-item") && node.getAttribute("type") === "group");
            if (isBoundary) break;

            if (!node.classList.contains("sdpi-item")) break; // unexpected content - stop rather than guess

            var next = node.nextElementSibling;
            wrapper.appendChild(node); // moves node out of its current position
            node = next;
        }

        if (wrapper.children.length === 0) return;

        group.appendChild(wrapper);

        // The card's own border now provides the separation a following <hr> was for.
        if (group.nextElementSibling && group.nextElementSibling.tagName === "HR") {
            group.nextElementSibling.remove();
        }
    });
}

window.addEventListener('beforeunload', function (e) {
    e.preventDefault();

    // Notify the plugin we are about to leave
    sendValueToPlugin('propertyInspectorWillDisappear', 'property_inspector');

    // Don't set a returnValue to the event, otherwise Chromium with throw an error.
});

function initPropertyInspector() {
    // Place to add functions
}


function addDynamicStyles(clrs) {
    const node = document.getElementById('#sdpi-dynamic-styles') || document.createElement('style');
    if (!clrs.mouseDownColor) clrs.mouseDownColor = fadeColor(clrs.highlightColor, -100);
    const clr = clrs.highlightColor.slice(0, 7);
    const clr1 = fadeColor(clr, 100);
    const clr2 = fadeColor(clr, 60);
    const metersActiveColor = fadeColor(clr, -60);

    node.setAttribute('id', 'sdpi-dynamic-styles');
    node.innerHTML = `

    input[type="radio"]:checked + label span,
    input[type="checkbox"]:checked + label span {
        background-color: ${clrs.highlightColor};
    }

    input[type="radio"]:active:checked + label span,
    input[type="radio"]:active + label span,
    input[type="checkbox"]:active:checked + label span,
    input[type="checkbox"]:active + label span {
      background-color: ${clrs.mouseDownColor};
    }

    input[type="radio"]:active + label span,
    input[type="checkbox"]:active + label span {
      background-color: ${clrs.buttonPressedBorderColor};
    }

    td.selected,
    td.selected:hover,
    li.selected:hover,
    li.selected {
      color: white;
      background-color: ${clrs.highlightColor};
    }

    .sdpi-file-label > label:active,
    .sdpi-file-label.file:active,
    label.sdpi-file-label:active,
    label.sdpi-file-info:active,
    input[type="file"]::-webkit-file-upload-button:active,
    button:active {
      background-color: ${clrs.buttonPressedBackgroundColor};
      color: ${clrs.buttonPressedTextColor};
      border-color: ${clrs.buttonPressedBorderColor};
    }

    ::-webkit-progress-value,
    meter::-webkit-meter-optimum-value {
        background: linear-gradient(${clr2}, ${clr1} 20%, ${clr} 45%, ${clr} 55%, ${clr2})
    }

    ::-webkit-progress-value:active,
    meter::-webkit-meter-optimum-value:active {
        background: linear-gradient(${clr}, ${clr2} 20%, ${metersActiveColor} 45%, ${metersActiveColor} 55%, ${clr})
    }
    `;
    document.body.appendChild(node);
};

/** FILE PREVIEW (Elite) */
/* Shows a small thumbnail + dimensions under a file picker once an image path is
   set, without needing any markup changes in the individual Property Inspector
   HTML files - see discussions/19. Skipped for non-image files (e.g. .wav click
   sounds, which also use the sdFile class). */

var ELITE_PREVIEWABLE_IMAGE_EXT = /\.(png|jpe?g|gif|bmp|ico|tiff?)$/i;

function getOrCreateFilePreview(id) {
    var existing = document.getElementById(id + "Preview");
    if (existing) return existing;

    var fileElem = document.getElementById(id);
    if (!fileElem) return null;

    var group = fileElem.closest(".sdpi-item-group.file") || fileElem.parentElement;
    if (!group || !group.parentElement) return null;

    // The file group's parent .sdpi-item lays its children out in a row; wrap it so the
    // preview drops to its own line below the picker instead of squeezing in beside it.
    group.parentElement.classList.add("sdpi-item-has-preview");

    var preview = document.createElement("div");
    preview.id = id + "Preview";
    preview.className = "sdpi-file-preview";
    preview.innerHTML =
        '<img id="' + id + 'PreviewImg">' +
        '<div class="sdpi-file-preview-info">' +
            '<div class="sdpi-file-preview-title">Image preview</div>' +
            '<div class="sdpi-file-preview-name" id="' + id + 'PreviewName"></div>' +
            '<div class="sdpi-file-preview-dims" id="' + id + 'PreviewDims"></div>' +
        '</div>';

    group.parentElement.insertBefore(preview, group.nextSibling);
    return preview;
}

function updateFilePreview(id, path) {
    var preview = getOrCreateFilePreview(id);
    if (!preview) return;

    if (!path || !ELITE_PREVIEWABLE_IMAGE_EXT.test(path)) {
        preview.classList.remove("visible");
        return;
    }

    var img = document.getElementById(id + "PreviewImg");
    var nameEl = document.getElementById(id + "PreviewName");
    var dimsEl = document.getElementById(id + "PreviewDims");

    var normalized = path.replace(/\\/g, "/");
    var url = "file:///" + encodeURI(normalized).replace(/#/g, "%23");

    img.onload = function () {
        dimsEl.innerText = img.naturalWidth + " × " + img.naturalHeight + " px";
        preview.classList.add("visible");
    };
    img.onerror = function () {
        preview.classList.remove("visible");
    };
    img.src = url;
    nameEl.innerText = normalized.substring(normalized.lastIndexOf("/") + 1);
}

/** UTILITIES */

/*
    Quick utility to lighten or darken a color (doesn't take color-drifting, etc. into account)
    Usage:
    fadeColor('#061261', 100); // will lighten the color
    fadeColor('#200867'), -100); // will darken the color
*/
function fadeColor(col, amt) {
    const min = Math.min, max = Math.max;
    const num = parseInt(col.replace(/#/g, ''), 16);
    const r = min(255, max((num >> 16) + amt, 0));
    const g = min(255, max((num & 0x0000FF) + amt, 0));
    const b = min(255, max(((num >> 8) & 0x00FF) + amt, 0));
    return '#' + (g | (b << 8) | (r << 16)).toString(16).padStart(6, 0);
}
