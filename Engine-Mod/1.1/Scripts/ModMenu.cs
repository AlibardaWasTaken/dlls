using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Mod
{
    public class ModMenu : MonoBehaviour
    {
        private List<ButtonWrapper> _wrappers = new List<ButtonWrapper>();
        public DialogBox dialog = null;
        public string title;
        private GameObject layout => dialog?.DialogButtonHolder?.gameObject;

        public ModMenu(string title = "<size=110%>MOD MENU</size>")
        {
            this.title = title;
        }

        public void AddButton(string name, UnityAction action)
        {
            DialogButton button = new DialogButton(name, false, action, () => Show());
            _wrappers.Add(new ButtonWrapper(button, null, null));
        }

        public void AddBoolButton(string variableName, Expression<Func<bool>> propertyExpression)
        {
            if (propertyExpression == null)
                throw new ArgumentNullException(nameof(propertyExpression));

            Func<bool> getter = propertyExpression.Compile();

            if (propertyExpression.Body is MemberExpression memberExpr)
            {
                ParameterExpression parameter = Expression.Parameter(typeof(bool), "value");
                BinaryExpression assign = Expression.Assign(memberExpr, parameter);
                Action<bool> setter = Expression.Lambda<Action<bool>>(assign, parameter).Compile();
                UnityAction action = () =>
                {
                    bool currentValue = getter();
                    setter(!currentValue);
                };

                DialogButton button = new DialogButton(variableName, false, action, () => Show());
                _wrappers.Add(new ButtonWrapper(button, typeof(bool), () => getter()));
            }
            else
            {
                throw new ArgumentException("Expression must refer to a variable", nameof(propertyExpression));
            }
        }

        public void AddValueButton<T>(string variableName, Expression<Func<T>> propertyExpression)
        {
            if (propertyExpression == null)
                throw new ArgumentNullException(nameof(propertyExpression));

            Func<T> getter = propertyExpression.Compile();

            if (propertyExpression.Body is MemberExpression memberExpr)
            {
                ParameterExpression parameter = Expression.Parameter(typeof(T), "value");
                BinaryExpression assign = Expression.Assign(memberExpr, parameter);
                Action<T> setter = Expression.Lambda<Action<T>>(assign, parameter).Compile();

                UnityAction action = async () =>
                {
                    T defaultValue = getter();
                    string title = $"Enter {variableName}:";
                    string textHint = $"Current: {defaultValue}";
                    Close();
                    T newValue = await _DialogTextEntry(defaultValue, title, textHint);
                    setter(newValue);
                };

                var button = new DialogButton("Set " + variableName, true, action);
                _wrappers.Add(new ButtonWrapper(button, null, () => getter()));
            }
            else
            {
                throw new ArgumentException("Expression must refer to a variable", nameof(propertyExpression));
            }
        }

        public void Show()
        {
            Close();

            dialog = DialogBoxManager.Dialog(title, NewButtons());

            if (layout.TryGetComponent(out HorizontalLayoutGroup HLG)) UnityEngine.Object.DestroyImmediate(HLG);
            layout.GetComponent<LayoutElement>().preferredHeight = _wrappers.Count * 150;
            layout.AddComponent<VerticalLayoutGroup>().spacing = 15;
            layout.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(10, 10, 20, 10);
        }

        public DialogButton[] NewButtons()
        {
            var dialogWrappers = _wrappers.Append(
                new ButtonWrapper(
                    new DialogButton("X", true, () => Close()),
                    null,
                    null
                )
            ).ToArray();

            for (int i = 0; i < dialogWrappers.Length; i++)
            {
                var wrapper = dialogWrappers[i];
                var button = wrapper.button;
                if (wrapper.type != null && wrapper.getter != null)
                {
                    if (wrapper.type == typeof(bool))
                    {
                        button.Label = wrapper.name + " : " + ((bool)wrapper.getter() ? "<color=green>ON</color>" : "<color=red>OFF</color>");
                    }
                    else
                    {
                        button.Label = wrapper.name + " : " + wrapper.getter();
                    }
                }
                wrapper.button = button;
                dialogWrappers[i] = wrapper;
            }

            return dialogWrappers.Select(item => item.button).ToArray();
        }

        public void Close()
        {
            if (dialog)
            {
                dialog.Close();
            }
        }

        private async Task<T> _DialogTextEntry<T>(T defaultValue, string title, string textHint)
        {
            string inputText = "";
            bool textInputed = false;

            DialogBox inputDialog = null;
            inputDialog = DialogBoxManager.TextEntry(
                title,
                textHint,
                new DialogButton("Apply", true, () => { inputText = inputDialog.EnteredText; textInputed = true; }),
                new DialogButton("Cancel", true, () => inputText = defaultValue.ToString()));

            while (!textInputed) await Task.Delay(2);

            if (inputText.Length > 0)
            {
                try
                {
                    return (T)Convert.ChangeType(inputText, typeof(T));
                }
                catch
                {
                    return defaultValue;
                }
            }
            return defaultValue;
        }

        public struct ButtonWrapper
        {
            public DialogButton button;
            public string name;
            public Type type;
            public Func<object> getter;

            public ButtonWrapper(DialogButton button, Type type, Func<object> getter)
            {
                this.button = button;
                this.name = button.Label;
                this.type = type;
                this.getter = getter;
            }
        }
    }
}
