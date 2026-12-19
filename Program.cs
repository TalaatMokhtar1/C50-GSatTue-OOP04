namespace Assignment08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            // a) What is Abstraction in Object-Oriented Programming?
            // b) Why is abstraction considered one of the four pillars of OOP?

            // a) إيه هو الAbstraction في الOOP؟
            //    - ال Abstraction معناه إننا نعرض للمستخدم التفاصيل الأساسية المهمة بس 
            //(إيه اللي الكلاس بيعمله)
            //      ونخفي التفاصيل الداخلية المعقدة بتاعة التنفيذ (بيعمله إزاي - )
            //    - في C# بنطبّقه باستخدام الـ Abstract Classes والـ Interfaces

            // b) ليه الAbstractionيعتبر واحد من الأركان الأربعة الأساسية للـ OOP؟
            //    1- (Reduces Complexity): بيخليك تتعامل مع الكود عن طريق واجهة بسيطة وواضحة من غير ما تشغل بالك بالتفاصيل الداخلية.
            //    2- (Loose Coupling & Maintainability): تقدر تغيّر التنفيذ الداخلي في أي وقت من غير ما الكود اللي بيستخدمه يتأثر.
            //    3- سهولة التوسّع (Extensibility): بيفرض عقد واضح (Contract) على أي كلاس جديد يتضاف للمشروع.
            #endregion

            #region Question 2
            // a) What is the difference between an Abstract Class and an Interface?
            // b) When would you choose an Interface instead of an Abstract Class?
            // c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?

            // a) الفرق بين الAbstract Class وال Interface:
            //    1- الوراثة المتعددة: الكلاس يقدر يورث من Abstract Class واحد بس، لكن يقدر يطبّق (implement) أكتر من Interface في نفس الوقت.
            //    2- ال Fields والConstructors: ال Abstract Class يقدر يحتوي على Fields و Constructors (للChaining) و Properties كاملة،
            //       أما الInterface مفيهوش Constructors ولا Instance Fields.
            //    3- التنفيذ (Implementation): الAbstract Class بيجمع بين كود مشترك منفذ و abstract members بدون body،
            //       أما ال Interface ده عقد (Contract) بيحدد الـ signatures اللي لازم الكلاسات تنفذها (ويمكن إضافة Default Implementation من C# 8).
            //    4- نوع العلاقة: الAbstract Class بيعبر عن علاقة "is-a" (كلاسات بتشارك صفات وكود مشترك زي Shipment)،
            //       أما الInterface بيعبّر عن علاقة "can-do" 

            // b) إمتى نختار Interface بدل Abstract Class؟
            //    1- لما نكون عايزين ندي نفس السلوك/القدرة (can-do) لكلاسات مختلفة ومش شرط يكون بينهم علاقة وراثة واحدة.
            //    2- لما الكلاس يحتاج يطبّق أكتر من عقد في نفس الوقت (Multiple Implementation، زي ITrackable و IInsurable مع بعض).
            //    3- لما نكون عايزين Loose Coupling وسهولة في التوسيع والاختبار من غير ما نربط الكلاسات بحالة أو كود مشترك.

            // c) هل الكلاس يقدر يورث من أكتر من Abstract Class؟ وهل يقدر يطبق أكتر من Interface؟
            //    - لأ، الكلاس في C# مينفعش يورث من أكتر من Abstract Class واحد (Single Inheritance فقط لتجنّب مشكلة الـ Diamond Problem).
            //    - أيوة، الكلاس يقدر يطبّق (implement) أكتر من Interface في نفس الوقت
            //      (زي: class StandardShipment : Shipment, ITrackable, IInsurable).

            #endregion

        }
    }
}
