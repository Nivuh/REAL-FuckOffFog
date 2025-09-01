Imports System
Imports BepInEx
Imports GorillaTag.Rendering
Imports UnityEngine

Namespace FuckOffFog
	' Token: 0x02000002 RID: 2
	<BepInPlugin("edp445akaloi.fuckofffog", "fuckofffog", "1.0.0")>
	Public Class Plugin
		Inherits BaseUnityPlugin

		' Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		Private Sub Update()
			If ZoneShaderSettings.activeInstance IsNot Nothing Then
				ZoneShaderSettings.activeInstance.SetGroundFogValue(Color.clear, 0F, 0F, 0F)
			End If
		End Sub
	End Class
End Namespace
