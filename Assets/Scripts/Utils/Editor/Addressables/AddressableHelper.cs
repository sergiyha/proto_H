using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEngine;

namespace Utils.Editor.Addressables
{
	public static class AddressableHelper
	{
		public static AddressableAssetEntry CreateAssetEntry<T>(T source, string groupName, string label, bool simplifyName = false) where T : Object
		{
			var entry = CreateAssetEntry(source, groupName, simplifyName);
			if (source != null)
			{
				source.AddAddressableAssetLabel(label);
			}

			return entry;
		}

		public static AddressableAssetEntry CreateAssetEntry<T>(T source, string groupName, bool simplifyName = false) where T : Object
		{
			if (source == null || string.IsNullOrEmpty(groupName) || !AssetDatabase.Contains(source))
				return null;

			var addressableSettings = AddressableAssetSettingsDefaultObject.Settings;
			var sourcePath = AssetDatabase.GetAssetPath(source);
			var sourceGuid = AssetDatabase.AssetPathToGUID(sourcePath);
			var address = simplifyName ? Path.GetFileNameWithoutExtension(sourcePath) : sourcePath;
			var group = !GroupExists(groupName) ? CreateGroup(groupName) : GetGroup(groupName);

			var entry = addressableSettings.CreateOrMoveEntry(sourceGuid, group);
			entry.address = address;


			addressableSettings.SetDirty(AddressableAssetSettings.ModificationEvent.EntryMoved, entry, true);

			return entry;
		}

		public static AddressableAssetEntry CreateAssetEntry<T>(T source) where T : Object
		{
			if (source == null || !AssetDatabase.Contains(source))
				return null;

			var addressableSettings = AddressableAssetSettingsDefaultObject.Settings;
			var sourcePath = AssetDatabase.GetAssetPath(source);
			var sourceGuid = AssetDatabase.AssetPathToGUID(sourcePath);
			var entry = addressableSettings.CreateOrMoveEntry(sourceGuid, addressableSettings.DefaultGroup);
			entry.address = sourcePath;

			addressableSettings.SetDirty(AddressableAssetSettings.ModificationEvent.EntryMoved, entry, true);

			return entry;
		}

		public static AddressableAssetGroup GetGroup(string groupName)
		{
			if (string.IsNullOrEmpty(groupName))
				return null;

			var addressableSettings = AddressableAssetSettingsDefaultObject.Settings;
			return addressableSettings.FindGroup(groupName);
		}

		public static AddressableAssetGroup CreateGroup(string groupName)
		{
			if (string.IsNullOrEmpty(groupName))
				return null;

			var addressableSettings = AddressableAssetSettingsDefaultObject.Settings;
			var group = addressableSettings.CreateGroup(groupName, false, false, false, addressableSettings.DefaultGroup.Schemas);

			addressableSettings.SetDirty(AddressableAssetSettings.ModificationEvent.GroupAdded, group, true);

			return group;
		}

		public static bool GroupExists(string groupName)
		{
			var addressableSettings = AddressableAssetSettingsDefaultObject.Settings;
			return addressableSettings.FindGroup(groupName) != null;
		}

		public static string[] GetAddressablesGroups()
		{
			return AddressableAssetSettingsDefaultObject.Settings.groups.Select(g => g.Name).ToArray();
		}

		public static List<string> GetAddressablesLabels()
		{
			return AddressableAssetSettingsDefaultObject.Settings.GetLabels();
		}
	}
}