using UnityEngine;
using TMPro;

public class LanguageManager : MonoBehaviour
{
    public static LanguageManager Instance { get; private set; }

    public AppLanguage currentLanguage = AppLanguage.EN;

    public TextMeshProUGUI languageButtonText;
    public TextMeshProUGUI btnIntroText;
    public TextMeshProUGUI btnWarningText;
    public TextMeshProUGUI btnCleaningText;
    public TextMeshProUGUI btnModesText;
    public TextMeshProUGUI specsContentText;

    // ✅ 新增功能按钮的文字引用
    public TextMeshProUGUI btnBoiledWater;
    public TextMeshProUGUI btnStew;
    public TextMeshProUGUI btnFloralTea;
    public TextMeshProUGUI btnSlowCook;
    public TextMeshProUGUI btnCongee;
    public TextMeshProUGUI btnBabyWater;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(this.gameObject);
    }

    public void OnLanguageButtonClicked()
    {
        currentLanguage = (AppLanguage)(((int)currentLanguage + 1) % 3);

        switch (currentLanguage)
        {
            case AppLanguage.EN:
                languageButtonText.text = "Language: EN";
                btnIntroText.text = "Product Intro";
                btnWarningText.text = "Important";
                btnCleaningText.text = "Cleaning";
                btnModesText.text = "Modes";

                specsContentText.text =
                "------Specifications------\n" +
                "Model: MTK 700\n" +
                "Voltage / Power: 220–240V, 500–600W\n" +
                "Net Weight: 0.86 kg\n" +
                "Dimensions: 120×120×220mm\n" +
                "Capacity: 700ML";

                // ✅ 功能按钮（EN）
                btnBoiledWater.text = "Boiled Water";
                btnStew.text = "Stew";
                btnFloralTea.text = "Floral & Fruit Tea";
                btnSlowCook.text = "Slow Cook";
                btnCongee.text = "Congee";
                btnBabyWater.text = "Baby Water";
                break;

            case AppLanguage.ZH:
                languageButtonText.text = "Language: ZH";
                btnIntroText.text = "产品介绍";
                btnWarningText.text = "重要指示";
                btnCleaningText.text = "清洁与保养";
                btnModesText.text = "模式";

                specsContentText.text =
                "------------规格------------\n" +
                "型号 : MTK 700\n" +
                "电压 / 功率 : 220–240V, 500–600W\n" +
                "净重 : 0.86 kg\n" +
                "尺寸 : 120×120×220mm\n" +
                "容量 : 700ML";

                // ✅ 功能按钮（中文）
                btnBoiledWater.text = "热水";
                btnStew.text = "炖煮";
                btnFloralTea.text = "花果茶";
                btnSlowCook.text = "慢炖";
                btnCongee.text = "煮粥";
                btnBabyWater.text = "婴儿用水";
                break;

            case AppLanguage.BM:
                languageButtonText.text = "Bahasa: BM";
                btnIntroText.text = "Pengenalan Produk";
                btnWarningText.text = "Arahan Penting";
                btnCleaningText.text = "Pembersihan";
                btnModesText.text = "Mod Memasak";

                specsContentText.text =
                "--------Spesifikasi--------\n" +
                "Model: MTK 700\n" +
                "Voltan / Kuasa: 220–240V, 500–600W\n" +
                "Berat Bersih: 0.86 kg\n" +
                "Dimensi: 120×120×220mm\n" +
                "Kapasiti: 700ML";

                // ✅ 功能按钮（马来文）
                btnBoiledWater.text = "Air Rebus";
                btnStew.text = "Rebus";
                btnFloralTea.text = "Teh Bunga & Buah";
                btnSlowCook.text = "Masak Perlahan";
                btnCongee.text = "Bubur";
                btnBabyWater.text = "Air Bayi";
                break;
        }

        Debug.Log("语言切换为：" + currentLanguage);
    }
}
