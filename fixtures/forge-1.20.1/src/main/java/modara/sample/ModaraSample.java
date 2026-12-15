package modara.sample;

import net.minecraft.network.chat.Component;
import net.minecraftforge.api.distmarker.Dist;
import net.minecraftforge.client.event.ClientPlayerNetworkEvent;
import net.minecraftforge.eventbus.api.SubscribeEvent;
import net.minecraftforge.fml.common.Mod;

@Mod(ModaraSample.ID)
public final class ModaraSample {
    public static final String ID = "modara_sample";

    @Mod.EventBusSubscriber(modid = ID, value = Dist.CLIENT)
    public static final class ClientEvents {
        @SubscribeEvent
        public static void onLogin(ClientPlayerNetworkEvent.LoggingIn event) {
            event.getPlayer().displayClientMessage(Component.literal("MODARA sample loaded"), false);
        }
    }
}
