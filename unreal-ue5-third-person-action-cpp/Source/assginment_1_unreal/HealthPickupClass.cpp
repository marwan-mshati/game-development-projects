#include "HealthPickupClass.h"
#include "TheCharacter.h"

AHealthPickupClass::AHealthPickupClass()
{
    PrimaryActorTick.bCanEverTick = true;
}

void AHealthPickupClass::Tick(float DeltaTime)
{
    Super::Tick(DeltaTime);

}

void AHealthPickupClass::OnOverlap(UPrimitiveComponent* OverlappedComp, AActor* OtherActor,
    UPrimitiveComponent* OtherComp, int32 BodyIndex,
    bool bFromSweep, const FHitResult& Sweep)
{
    if (ATheCharacter* Player = Cast<ATheCharacter>(OtherActor))
    {
        if (Player->GetHealth() < Player->MaxHealth)
        {
            float NewHealth = Player->GetHealth() + HealAmount;
            Player->SetHealth(NewHealth);

            UE_LOG(LogTemp, Log, TEXT("Player healed. New Health: %f"), Player->GetHealth());
        }

        Destroy();
    }
}
