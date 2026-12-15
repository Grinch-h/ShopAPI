/* ============================================================
   ShopAPI Admin — общий клиентский скрипт.
   Всё поведение привязано к data-атрибутам, чтобы страницы
   оставались разметкой без инлайн-скриптов.
   ============================================================ */
(function () {
    'use strict';

    /* ===== Уведомления ===== */
    document.addEventListener('click', function (event) {
        var closer = event.target.closest('[data-dismiss-notice]');
        if (closer) {
            var notice = closer.closest('.notice');
            if (notice) {
                notice.remove();
            }
        }
    });

    /* ===== Загрузчик изображений ===== */

    function initImageUploader(root) {
        var keyInput = root.querySelector('.image-uploader-key');
        var fileInput = root.querySelector('.image-uploader-input');
        var clearButton = root.querySelector('.image-uploader-clear');
        var preview = root.querySelector('.image-uploader-preview');
        var previewImage = preview ? preview.querySelector('img') : null;
        var errorBox = root.querySelector('.image-uploader-error');
        var uploadUrl = root.dataset.uploadUrl || '/Admin/Endpoints/UploadImage';

        function showPreview(url) {
            if (!preview || !previewImage) {
                return;
            }

            if (url) {
                previewImage.src = url;
                preview.hidden = false;
            } else {
                previewImage.removeAttribute('src');
                preview.hidden = true;
            }
        }

        function showError(message) {
            if (errorBox) {
                errorBox.textContent = message || '';
            }
        }

        showPreview(root.dataset.currentUrl);

        if (clearButton) {
            clearButton.addEventListener('click', function () {
                keyInput.value = '';
                fileInput.value = '';
                showError('');
                showPreview('');
            });
        }

        fileInput.addEventListener('change', function () {
            var file = fileInput.files && fileInput.files[0];
            if (!file) {
                return;
            }

            showError('');

            var form = root.closest('form');
            var tokenInput = form ? form.querySelector('input[name="__RequestVerificationToken"]') : null;
            var token = tokenInput ? tokenInput.value : '';

            var data = new FormData();
            data.append('file', file);
            if (token) {
                data.append('__RequestVerificationToken', token);
            }

            fetch(uploadUrl, {
                method: 'POST',
                body: data,
                headers: token ? { RequestVerificationToken: token } : {}
            })
                .then(function (response) {
                    return response.json()
                        .catch(function () { return {}; })
                        .then(function (payload) { return { ok: response.ok, payload: payload }; });
                })
                .then(function (result) {
                    if (!result.ok) {
                        showError(result.payload.error || 'Не удалось загрузить файл');
                        fileInput.value = '';
                        return;
                    }

                    keyInput.value = result.payload.key;
                    showPreview(result.payload.url);
                    fileInput.value = '';
                })
                .catch(function () {
                    showError('Сервер недоступен, попробуйте позже');
                });
        });
    }

    function initImageUploaders() {
        document.querySelectorAll('.image-uploader').forEach(function (root) {
            if (root.dataset.uploaderReady === '1') {
                return;
            }

            root.dataset.uploaderReady = '1';
            initImageUploader(root);
        });
    }

    window.initImageUploaders = initImageUploaders;

    /* ===== Добавление ещё одного блока загрузчика ===== */

    document.querySelectorAll('[data-add-image]').forEach(function (button) {
        button.addEventListener('click', function () {
            var container = document.querySelector(button.dataset.addImage);
            if (!container) {
                return;
            }

            var template = container.querySelector('.image-uploader');
            var limit = Number(button.dataset.max || 10);

            if (!template || container.querySelectorAll('.image-uploader').length >= limit) {
                return;
            }

            var clone = template.cloneNode(true);
            clone.dataset.uploaderReady = '0';
            clone.dataset.currentUrl = '';

            clone.querySelectorAll('input').forEach(function (input) {
                input.value = '';
                input.removeAttribute('id');
            });

            var preview = clone.querySelector('.image-uploader-preview');
            if (preview) {
                preview.hidden = true;
                var image = preview.querySelector('img');
                if (image) {
                    image.removeAttribute('src');
                }
            }

            var error = clone.querySelector('.image-uploader-error');
            if (error) {
                error.textContent = '';
            }

            container.appendChild(clone);
            initImageUploaders();
        });
    });

    /* ===== Категория: блокировка унаследованных атрибутов ===== */

    var parentSelect = document.getElementById('parentCategory');
    var attributeSelect = document.getElementById('attributeIds');

    if (parentSelect && attributeSelect && attributeSelect.dataset.inheritedMap) {
        var inheritedMap = {};

        try {
            inheritedMap = JSON.parse(attributeSelect.dataset.inheritedMap) || {};
        } catch (e) {
            inheritedMap = {};
        }

        var syncInherited = function () {
            var inherited = (inheritedMap[parentSelect.value] || []).map(String);

            Array.prototype.forEach.call(attributeSelect.options, function (option) {
                var blocked = inherited.indexOf(option.value) !== -1;
                option.disabled = blocked;

                if (blocked) {
                    option.selected = false;
                }
            });
        };

        parentSelect.addEventListener('change', syncInherited);
        syncInherited();
    }

    /* ===== Товар: поля атрибутов зависят от категории ===== */

    var attributesBox = document.getElementById('productAttributes');

    if (attributesBox && attributesBox.dataset.attributes) {
        var attributesByCategory = {};
        var initialValues = [];

        try {
            attributesByCategory = JSON.parse(attributesBox.dataset.attributes) || {};
            initialValues = JSON.parse(attributesBox.dataset.initial || '[]') || [];
        } catch (e) {
            attributesByCategory = {};
            initialValues = [];
        }

        var categorySelect = document.getElementById('categorySelect');

        var hidden = function (name, value) {
            var input = document.createElement('input');
            input.type = 'hidden';
            input.name = name;
            input.value = value;
            return input;
        };

        var renderAttributes = function (applyInitial) {
            var attributes = attributesByCategory[categorySelect.value] || [];
            attributesBox.innerHTML = '';

            if (!attributes.length) {
                var note = document.createElement('div');
                note.className = 'empty catalog-empty';
                note.innerHTML = categorySelect.value
                    ? '<strong>Атрибутов нет</strong>У выбранной категории нет обязательных атрибутов.'
                    : '<strong>Сначала выберите категорию</strong>Поля атрибутов появятся автоматически.';
                attributesBox.appendChild(note);
                return;
            }

            attributes.forEach(function (attribute, index) {
                var wrapper = document.createElement('div');
                wrapper.className = 'mb-3';

                var label = document.createElement('label');
                label.className = 'form-label';
                label.textContent = attribute.name
                    + (attribute.unit ? ', ' + attribute.unit : '')
                    + (attribute.isActive ? '' : ' (выключен)');
                wrapper.appendChild(label);

                wrapper.appendChild(hidden('Input.AttributeValues[' + index + '].AttributeId', attribute.id));
                wrapper.appendChild(hidden('Input.AttributeValues[' + index + '].ValueType', attribute.valueType));

                var field;

                if (attribute.valueType === 'Bool') {
                    field = document.createElement('select');
                    field.className = 'form-select';
                    field.name = 'Input.AttributeValues[' + index + '].Bool';
                    field.innerHTML = '<option value="">— не задано —</option>'
                        + '<option value="true">Да</option>'
                        + '<option value="false">Нет</option>';
                } else {
                    field = document.createElement('input');
                    field.type = 'text';
                    field.className = 'form-control';
                    field.autocomplete = 'off';

                    if (attribute.valueType === 'Decimal') {
                        field.inputMode = 'decimal';
                    } else {
                        field.maxLength = 50;
                    }

                    field.name = 'Input.AttributeValues[' + index + '].'
                        + (attribute.valueType === 'Decimal' ? 'Decimal' : 'Text');
                }

                if (applyInitial) {
                    var saved = initialValues.filter(function (value) {
                        return String(value.attributeId) === String(attribute.id);
                    })[0];

                    if (saved) {
                        if (attribute.valueType === 'Bool') {
                            field.value = saved.boolValue === true ? 'true' : (saved.boolValue === false ? 'false' : '');
                        } else if (attribute.valueType === 'Decimal') {
                            field.value = saved.decimalValue === null || saved.decimalValue === undefined
                                ? ''
                                : saved.decimalValue;
                        } else {
                            field.value = saved.textValue || '';
                        }
                    }
                }

                wrapper.appendChild(field);
                attributesBox.appendChild(wrapper);
            });
        };

        if (categorySelect) {
            categorySelect.addEventListener('change', function () {
                renderAttributes(false);
            });

            renderAttributes(true);
        }
    }

    /* ===== Кликабельные строки таблиц ===== */

    document.addEventListener('click', function (event) {
        if (event.target.closest('a, button, input, select, textarea, label, form')) {
            return;
        }

        var row = event.target.closest('[data-href]');
        if (row) {
            window.location.href = row.dataset.href;
        }
    });

    /* ===== Дерево: клик по строке раскрывает ветку ===== */

    document.addEventListener('click', function (event) {
        if (event.target.closest('a, button, input, select, textarea, label, form')) {
            return;
        }

        var row = event.target.closest('.tree-row--clickable');
        var toggle = row ? row.querySelector('[data-tree-toggle]') : null;

        if (toggle) {
            toggle.click();
        }
    });

    /* ===== Атрибут: единица измерения только для числа ===== */

    var typeSelect = document.getElementById('valueType');
    var unitBlock = document.getElementById('unitBlock');

    if (typeSelect && unitBlock) {
        var unitInput = unitBlock.querySelector('input');

        var syncUnit = function () {
            var isDecimal = typeSelect.value === 'Decimal';
            unitBlock.style.display = isDecimal ? '' : 'none';

            if (!isDecimal && unitInput) {
                unitInput.value = '';
            }
        };

        typeSelect.addEventListener('change', syncUnit);
        syncUnit();
    }

    /* ===== Дерево категорий ===== */

    document.addEventListener('click', function (event) {
        var toggle = event.target.closest('[data-tree-toggle]');
        if (!toggle) {
            return;
        }

        var node = toggle.closest('.tree-node');
        var children = node ? node.querySelector('.tree-children') : null;

        if (!children) {
            return;
        }

        var expanded = toggle.getAttribute('aria-expanded') === 'true';
        toggle.setAttribute('aria-expanded', String(!expanded));
        children.hidden = expanded;
    });

    var expandButtons = document.querySelectorAll('[data-tree-expand]');

    expandButtons.forEach(function (button) {
        button.addEventListener('click', function () {
            var expand = button.dataset.treeExpand === 'open';

            document.querySelectorAll('.tree-toggle[aria-expanded]').forEach(function (toggle) {
                var node = toggle.closest('.tree-node');
                var children = node ? node.querySelector('.tree-children') : null;

                if (!children) {
                    return;
                }

                toggle.setAttribute('aria-expanded', String(expand));
                children.hidden = !expand;
            });
        });
    });

    /* ===== Старт ===== */

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', initImageUploaders);
    } else {
        initImageUploaders();
    }
})();
