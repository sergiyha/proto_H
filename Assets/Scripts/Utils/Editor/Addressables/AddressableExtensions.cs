using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;

namespace Utils.Editor.Addressables
{
	public static class AddressableExtensions
	{
		public static void RemoveAddressableAssetLabel(this Object source, string label)
		{
			if (source == null || !AssetDatabase.Contains(source))
				return;

			var entry = source.GetAddressableAssetEntry();
			if (entry != null && entry.labels.Contains(label))
			{
				entry.labels.Remove(label);

				AddressableAssetSettingsDefaultObject.Settings.SetDirty(AddressableAssetSettings.ModificationEvent.LabelRemoved, entry, true);
			}
		}

		public static void AddAddressableAssetLabel(this Object source, string label)
		{
			if (source == null || !AssetDatabase.Contains(source))
				return;

			var entry = source.GetAddressableAssetEntry();
			if (entry != null && !entry.labels.Contains(label))
			{
				entry.labels.Add(label);

				AddressableAssetSettingsDefaultObject.Settings.SetDirty(AddressableAssetSettings.ModificationEvent.LabelAdded, entry, true);
			}
		}

		public static void SetAddressableAssetAddress(this Object source, string address)
		{
			if (source == null || !AssetDatabase.Contains(source))
				return;

			var entry = source.GetAddressableAssetEntry();
			if (entry != null)
			{
				entry.address = address;
			}
		}

		public static void SetAddressableAssetLabel(this Object source, string label)
		{
			if (source == null || !AssetDatabase.Contains(source))
				return;

			var entry = source.GetAddressableAssetEntry();
			if (entry != null)
			{
				entry.SetLabel(label, true);
			}
		}

		public static void SetAddressableAssetGroup(this Object source, string groupName)
		{
			if (source == null || !AssetDatabase.Contains(source))
				return;

			var group = !AddressableHelper.GroupExists(groupName) ? AddressableHelper.CreateGroup(groupName) : AddressableHelper.GetGroup(groupName);
			source.SetAddressableAssetGroup(group);
		}

		public static void SetAddressableAssetGroup(this Object source, AddressableAssetGroup group)
		{
			if (source == null || !AssetDatabase.Contains(source))
				return;

			var entry = source.GetAddressableAssetEntry();
			if (entry != null && !source.IsInAddressableAssetGroup(group.Name))
			{
				entry.parentGroup = group;
			}
		}

		public static HashSet<string> GetAddressableAssetLabels(this Object source)
		{
			if (source == null || !AssetDatabase.Contains(source))
				return null;

			var entry = source.GetAddressableAssetEntry();
			return entry?.labels;
		}

		public static string GetAddressableAssetPath(this Object source)
		{
			if (source == null || !AssetDatabase.Contains(source))
				return string.Empty;

			var entry = source.GetAddressableAssetEntry();
			return entry != null ? entry.address : string.Empty;
		}

		public static bool IsInAddressableAssetGroup(this Object source, string groupName)
		{
			if (source == null || !AssetDatabase.Contains(source))
				return false;

			var group = source.GetCurrentAddressableAssetGroup();
			return group != null && group.Name == groupName;
		}

		public static AddressableAssetGroup GetCurrentAddressableAssetGroup(this Object source)
		{
			if (source == null || !AssetDatabase.Contains(source))
				return null;

			var entry = source.GetAddressableAssetEntry();
			return entry?.parentGroup;
		}

		public static AddressableAssetEntry GetAddressableAssetEntry(this Object source)
		{
			if (source == null || !AssetDatabase.Contains(source))
				return null;

			var addressableSettings = AddressableAssetSettingsDefaultObject.Settings;
			var sourcePath = AssetDatabase.GetAssetPath(source);
			var sourceGuid = AssetDatabase.AssetPathToGUID(sourcePath);

			return addressableSettings.FindAssetEntry(sourceGuid);
		}

		public static void SetAddressableGroup(this Object obj, string groupName, string addressOverride = "")
		{
			var settings = AddressableAssetSettingsDefaultObject.Settings;

			if (settings == null) return;
			var group = settings.FindGroup(groupName);
			if (!group)
				group = settings.CreateGroup(groupName, false, false, true, null, typeof(ContentUpdateGroupSchema), typeof(BundledAssetGroupSchema));

			var assetpath = AssetDatabase.GetAssetPath(obj);
			var guid = AssetDatabase.AssetPathToGUID(assetpath);

			var e = settings.CreateOrMoveEntry(guid, group, false, false);
			var entriesAdded = new List<AddressableAssetEntry> { e };
			if (!string.IsNullOrEmpty(addressOverride))
			{
				e.address = addressOverride;
			}

			group.SetDirty(AddressableAssetSettings.ModificationEvent.EntryMoved, entriesAdded, false, true);
			settings.SetDirty(AddressableAssetSettings.ModificationEvent.EntryMoved, entriesAdded, true, false);
		}

		public static GameObject GetPrefabByAddress(string address, string groupName)
		{
			if (AddressableAssetSettingsDefaultObject.Settings == null) return null;
			if (string.IsNullOrEmpty(groupName))
			{
				foreach (var group in AddressableAssetSettingsDefaultObject.Settings.groups)
				{
					var assetEntry = group.entries.FirstOrDefault(e => e.address.Equals(address));
					if (assetEntry == null)
						continue;
					var asset = assetEntry.MainAsset as GameObject;
					return asset == null ? null : asset;
				}
			}
			else
			{
				var group = AddressableAssetSettingsDefaultObject.Settings.FindGroup(groupName);
				if (group != null)
				{
					var assetEntry = group.entries.FirstOrDefault(e => e.address.Equals(address));
					if (assetEntry != null)
					{
						var asset = assetEntry.MainAsset as GameObject;
						return asset == null ? null : asset;
					}
				}
			}

			return null;
		}
	}
}