#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Effect;

namespace Effect.Editor
{
    [CustomPropertyDrawer(typeof(VfxParameterSelectionAttribute))]
    public class VfxParameterSelectionDrawer : PropertyDrawer
    {
        private List<Type> _supportedTypes;

        // 子プロパティ（展開される中身）を描画するため、プロパティの高さを計算する
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            float height = EditorGUIUtility.singleLineHeight; // 型選択ドロップダウンの高さ

            // 中身がヌルでなく、インスペクターが展開（開いている）状態なら高さを加算
            if (property.managedReferenceValue != null && property.isExpanded)
            {
                // parameterName と value の2行分 ＋ 行間の余白を追加
                height += EditorGUIUtility.singleLineHeight * 2 + 10;
            }
            return height;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            if (_supportedTypes == null)
            {
                _supportedTypes = GetSupportedTypes();
            }

            // 1. 型選択ドロップダウンの描画
            Rect dropdownRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);

            string currentTypeName = "Null (Empty)";
            if (property.managedReferenceValue != null)
            {
                Type currentType = property.managedReferenceValue.GetType();
                currentTypeName = GetReadableTypeName(currentType);
            }

            // 左側に開閉矢印（トグル）を出し、右側にドロップダウンを配置
            property.isExpanded = EditorGUI.Foldout(new Rect(dropdownRect.x, dropdownRect.y, 15, dropdownRect.height), property.isExpanded, GUIContent.none);
            Rect buttonRect = new Rect(dropdownRect.x + 15, dropdownRect.y, dropdownRect.width - 15, dropdownRect.height);

            if (EditorGUI.DropdownButton(buttonRect, new GUIContent($"{label.text} : {currentTypeName}"), FocusType.Keyboard))
            {
                GenericMenu menu = new GenericMenu();
                menu.AddItem(new GUIContent("Null"), property.managedReferenceValue == null, () =>
                {
                    property.managedReferenceValue = null;
                    property.serializedObject.ApplyModifiedProperties();
                });

                foreach (Type type in _supportedTypes)
                {
                    string menuName = GetReadableTypeName(type);
                    bool isSelected = property.managedReferenceValue != null && property.managedReferenceValue.GetType() == type;

                    menu.AddItem(new GUIContent(menuName), isSelected, () =>
                    {
                        property.managedReferenceValue = Activator.CreateInstance(type);
                        property.isExpanded = true; // 生成時に自動で展開する
                        property.serializedObject.ApplyModifiedProperties();
                    });
                }
                menu.ShowAsContext();
            }

            // 2. 展開された入力ボックス（子プロパティ）の描画
            if (property.managedReferenceValue != null && property.isExpanded)
            {
                EditorGUI.indentLevel++;

                // シリアライズされた子要素を取得するパスを生成
                SerializedProperty propName = property.FindPropertyRelative("parameterName");
                SerializedProperty propValue = property.FindPropertyRelative("value");

                float currentY = position.y + EditorGUIUtility.singleLineHeight + 4;

                // parameterName の入力ボックス
                if (propName != null)
                {
                    Rect nameRect = new Rect(position.x, currentY, position.width, EditorGUIUtility.singleLineHeight);
                    EditorGUI.PropertyField(nameRect, propName);
                    currentY += EditorGUIUtility.singleLineHeight + 2;
                }

                // value の入力ボックス（型に応じて自動でインプットUIが変わる）
                if (propValue != null)
                {
                    Rect valueRect = new Rect(position.x, currentY, position.width, EditorGUIUtility.singleLineHeight);
                    EditorGUI.PropertyField(valueRect, propValue, true);
                }

                EditorGUI.indentLevel--;
            }

            EditorGUI.EndProperty();
        }

        private List<Type> GetSupportedTypes()
        {
            List<Type> types = new List<Type>();
            Type targetGenericType = typeof(VfxParameter<>);
            Type[] valueTypes = { typeof(float), typeof(int), typeof(bool), typeof(Vector3), typeof(Color), typeof(Texture) };

            foreach (Type t in valueTypes)
            {
                try
                {
                    Type concreteType = targetGenericType.MakeGenericType(t);
                    types.Add(concreteType);
                }
                catch (Exception) { }
            }
            return types;
        }

        private string GetReadableTypeName(Type type)
        {
            if (type.IsGenericType)
            {
                Type genericArg = type.GetGenericArguments()[0];
                return $"{type.Name.Split('`')[0]}<{genericArg.Name}>";
            }
            return type.Name;
        }
    }
}
#endif
